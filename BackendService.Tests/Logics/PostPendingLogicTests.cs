using AutoMapper;
using BackendService.BLL.Interfaces;
using BackendService.BLL.Logics;
using BackendService.Common.DTO;
using FluentValidation;
using FluentValidation.Results;
using MassTransit;
using Microsoft.AspNetCore.Diagnostics;
using Moq;
using Shared.Contracts.DTO;
using Shared.Contracts.Enum;
using Shared.Contracts.Exceptions;
using ValidationException = Shared.Contracts.Exceptions.ValidationException;

namespace BackendService.Tests.Logics
{
    public class PostPendingLogicTests
    {
        private readonly Mock<IPostPendingRepository> _postPendingRepository;
        private readonly Mock<IPostRepository> _postRepository;
        private readonly Mock<IPublishEndpoint> _publishEndpoint;
        private readonly Mock<IValidator<PostPendingEditDTO>> _validator;
        private readonly Mock<IMapper> _mapper;
        private readonly IPostPendingLogic _postPendingLogic;

        public PostPendingLogicTests()
        {
            _postPendingRepository = new Mock<IPostPendingRepository>();
            _postRepository = new Mock<IPostRepository>();
            _publishEndpoint = new Mock<IPublishEndpoint>();
            _validator = new Mock<IValidator<PostPendingEditDTO>>();
            _mapper = new Mock<IMapper>();
            _postPendingLogic = new PostPendingLogic(
                _postPendingRepository.Object, 
                _postRepository.Object, 
                _validator.Object, 
                _mapper.Object);
        }

        [Theory]
        [InlineData(2, 10, "11111111-1111-1111-1111-111111111111", "22222222-2222-2222-2222-222222222222")]
        [InlineData(0, 11, "11111111-1111-1111-1111-111111111111", "22222222-2222-2222-2222-222222222222")]
        public async Task SavePostPending_UserIsNotOwner_ThrowsForbiddenException(
            int id, 
            int postId, 
            string userIdString, 
            string ownerIdString
        )
        {
            var userId = Guid.Parse(userIdString);
            var ownerId = Guid.Parse(ownerIdString);
            var fakeDTO = new PostPendingEditDTO { Id = id, PostId = postId };
            var fakePostPending = new PostPendingViewDTO { 
                Id = id, 
                PostId = postId, 
                UserId = ownerId, 
                Status = ModerationStatusEnum.Rejected };
            var validationResult = new ValidationResult();

            _validator.Setup(c => c.ValidateAsync(fakeDTO, It.IsAny<CancellationToken>())).ReturnsAsync(validationResult);
            _postPendingRepository.Setup(c => c.GetPostPendingById(id, It.IsAny<CancellationToken>())).ReturnsAsync(fakePostPending);
            _postRepository.Setup(c => c.GetUserIdByPostId(postId, It.IsAny<CancellationToken>())).ReturnsAsync(ownerId);

            await Assert.ThrowsAsync<ForbiddenException>(async () => await _postPendingLogic.SavePostPending(fakeDTO, userId));

            _postPendingRepository.Verify(c => c.SavePostPending(fakeDTO, userId, It.IsAny<CancellationToken>()), Times.Never);
        }

        [Theory]
        [InlineData(-1, -1)]
        [InlineData(1, -1)]
        [InlineData(1, 11)]
        public async Task SavePostPending_InvalidId_ThrowsValidationException(int id, int postId)
        {
            var userId = Guid.NewGuid();
            var fakeDTO = new PostPendingEditDTO { Id = id, PostId = postId };
            var failures = new List<ValidationFailure> { new ("Id", "Id должен быть положительным числом")};
            var validationResult = new ValidationResult(failures);

            _validator.Setup(c => c.ValidateAsync(fakeDTO, It.IsAny<CancellationToken>())).ReturnsAsync(validationResult);

            await Assert.ThrowsAsync<ValidationException>(async () => await _postPendingLogic.SavePostPending(fakeDTO, userId));

            _postPendingRepository.Verify(c => c.SavePostPending(fakeDTO, userId, It.IsAny<CancellationToken>()), Times.Never);
        }

		[Theory]
		[InlineData(0, 1, "11111111-1111-1111-1111-111111111111", "11111111-1111-1111-1111-111111111111", ModerationStatusEnum.Approved)]
		[InlineData(1, 1, "11111111-1111-1111-1111-111111111111", "11111111-1111-1111-1111-111111111111", ModerationStatusEnum.Rejected)]
		public async Task SavePostPending_SavesPost(
            int id, 
            int postId, 
            string userIdString, 
            string ownerIdString, 
            ModerationStatusEnum status
        )
		{
			var userId = Guid.Parse(userIdString);
			var ownerId = Guid.Parse(ownerIdString);
            var fakePostPending = new PostPendingViewDTO { Id = id, PostId = postId, UserId = ownerId, Status = status };
			var fakeDTO = new PostPendingEditDTO { Id = id, PostId = postId };
            var validationResult = new ValidationResult();

            _validator.Setup(c => c.ValidateAsync(fakeDTO, It.IsAny<CancellationToken>())).ReturnsAsync(validationResult);
            _postPendingRepository.Setup(c => c.GetPostPendingById(id, It.IsAny<CancellationToken>())).ReturnsAsync(fakePostPending);
            _postRepository.Setup(c => c.GetUserIdByPostId(postId, It.IsAny<CancellationToken>())).ReturnsAsync(ownerId);

			_postPendingRepository.Setup(c => c.SavePostPending(fakeDTO, userId, It.IsAny<CancellationToken>())).ReturnsAsync(fakeDTO);

			var result = await _postPendingLogic.SavePostPending(fakeDTO, userId);

			Assert.NotNull(result);
			Assert.Equal(fakeDTO.Id, result.Id);
			Assert.Equal(fakeDTO.PostId, result.PostId);

			_postPendingRepository.Verify(c => c.SavePostPending(fakeDTO, userId, It.IsAny<CancellationToken>()), Times.Once);
		}

		[Theory]
        [InlineData(2, 0)]
        [InlineData(2, 3)]
        public async Task ApprovePost_Success_CallsSaveAndDeleteAndSaveChanges(int postPendingId, int postId)
        {
            var userId = Guid.NewGuid();
            Guid? correlationId = Guid.NewGuid();
            var fakeDTO = new PostPendingViewDTO { Id = postPendingId, PostId = postId, UserId = userId, MessageId = correlationId.Value };
            var expectedEvent = new PostEditDTO { Id = (int)fakeDTO.PostId };

            _postPendingRepository.Setup(c => c.GetPostPendingById(postPendingId, It.IsAny<CancellationToken>())).ReturnsAsync(fakeDTO);
            _mapper.Setup(c => c.Map<PostEditDTO>(fakeDTO)).Returns(expectedEvent);
            _postRepository.Setup(c => c.AddPost(expectedEvent, fakeDTO.UserId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
			_postPendingRepository.Setup(c => c.DeletePostPending(
                postPendingId, 
                correlationId.Value, 
                It.IsAny<CancellationToken>())).ReturnsAsync(true);

            await _postPendingLogic.TryApprovePost(postPendingId, correlationId);

            _postPendingRepository.Verify(c => c.GetPostPendingById(postPendingId, It.IsAny<CancellationToken>()), Times.Once);
            _mapper.Verify(c => c.Map<PostEditDTO>(fakeDTO), Times.Once);
            _postRepository.Verify(c => c.AddPost(expectedEvent, fakeDTO.UserId, It.IsAny<CancellationToken>()), Times.Once);
            _postPendingRepository.Verify(c => c.DeletePostPending(
                postPendingId, 
                correlationId.Value, 
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData(2, 0)]
        public async Task ApprovePost_SavePostThrows_ThrowsInvalidOperationException(int postPendingId, int postId)
        {
            var userId = Guid.NewGuid();
            Guid? correlationId = Guid.NewGuid();
            var fakeDTO = new PostPendingViewDTO { Id = postPendingId, PostId = postId, UserId = userId, MessageId = correlationId.Value };
            var expectedEvent = new PostEditDTO { Id = (int)fakeDTO.PostId };

            _postPendingRepository.Setup(c => c.GetPostPendingById(postPendingId, It.IsAny<CancellationToken>())).ReturnsAsync(fakeDTO);
            _mapper.Setup(c => c.Map<PostEditDTO>(fakeDTO)).Returns(expectedEvent);
            _postRepository.Setup(c => c.AddPost(expectedEvent, fakeDTO.UserId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _postPendingRepository.Setup(c => c.DeletePostPending(
                postPendingId,
                correlationId.Value, 
                It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(async() => 
                await _postPendingLogic.TryApprovePost(postPendingId, correlationId));

            _postPendingRepository.Verify(c => c.GetPostPendingById(postPendingId, It.IsAny<CancellationToken>()), Times.Once);
            _mapper.Verify(c => c.Map<PostEditDTO>(fakeDTO), Times.Once);
            _postRepository.Verify(c => c.AddPost(expectedEvent, fakeDTO.UserId, It.IsAny<CancellationToken>()), Times.Once);
            _postPendingRepository.Verify(c => c.DeletePostPending(
                postPendingId, 
                correlationId.Value, 
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData(2)]
        public async Task RejectPost_Success_CallsUpdateModerationResult(int postPendingId)
        {
            var fakeDTO = new PostModeratedEvent { PendingId = postPendingId };
            Guid? correlationId = Guid.NewGuid();
            _postPendingRepository.Setup(c => c.UpdateModerationResult(
                fakeDTO, 
                correlationId.Value, 
                It.IsAny<CancellationToken>())).ReturnsAsync(true);

            await _postPendingLogic.TryRejectPost(fakeDTO, correlationId);

            _postPendingRepository.Verify(c => c.UpdateModerationResult(
                fakeDTO, 
                correlationId.Value, 
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData(2)]
        public async Task RejectPost_UpdateModerationResultThrows_ThrowsInvalidOperationException(int postPendingId)
        {
            var fakeDTO = new PostModeratedEvent { PendingId = postPendingId };
            Guid? correlationId = Guid.NewGuid();
            _postPendingRepository.Setup(c => c.UpdateModerationResult(
                fakeDTO, 
                correlationId.Value, 
                It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(async() => 
                await _postPendingLogic.TryRejectPost(fakeDTO, correlationId));

            _postPendingRepository.Verify(c => c.UpdateModerationResult(
                fakeDTO, 
                correlationId.Value, 
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ApprovePost_CorrelationIdMismatch_DoesNotApprovePost()
        {
            var fakeDTO = new PostPendingViewDTO
            {
                Id = 1,
                MessageId = Guid.NewGuid()
            };
            var correlationId = Guid.NewGuid();

            _postPendingRepository.Setup(c => c.GetPostPendingById(1, It.IsAny<CancellationToken>())).ReturnsAsync(fakeDTO);

            var result = await _postPendingLogic.TryApprovePost(1, correlationId);

            Assert.False(result);

            _postRepository.Verify(c => c.AddPost(It.IsAny<PostEditDTO>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
            _postPendingRepository.Verify(c => c.DeletePostPending(1, It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
