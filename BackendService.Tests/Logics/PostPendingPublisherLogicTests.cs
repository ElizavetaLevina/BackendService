using AutoMapper;
using BackendService.BLL.Interfaces;
using BackendService.BLL.Logics;
using BackendService.Common.DTO;
using GreenPipes;
using MassTransit;
using Microsoft.Extensions.Logging;
using Moq;
using Shared.Contracts.DTO;

namespace BackendService.Tests.Logics
{
    public class PostPendingPublisherLogicTests
    {
        private readonly Mock<IPostPendingRepository> _postPendingRepository;
        private readonly Mock<IPublishEndpoint> _publishEndpoint;
        private readonly Mock<IUnitOfWork> _unitOfWork;
        private readonly Mock<ILogger<IPostPendingPublisherLogic>> _logger;
        private readonly Mock<IMapper> _mapper;
        private readonly IPostPendingPublisherLogic _publisherLogic;

        public PostPendingPublisherLogicTests()
        {
            _postPendingRepository = new Mock<IPostPendingRepository>();
            _publishEndpoint = new Mock<IPublishEndpoint>();
            _unitOfWork = new Mock<IUnitOfWork>();
            _logger = new Mock<ILogger<IPostPendingPublisherLogic>>();
            _mapper = new Mock<IMapper>();

            _unitOfWork.Setup(c => c.ExecuteInTransactionAsync(It.IsAny<Func<Task>>(), It.IsAny<CancellationToken>()))
                .Returns<Func<Task>, CancellationToken>((action, _) => action());

            _publisherLogic = new PostPendingPublisherLogic(
                _postPendingRepository.Object,
                _publishEndpoint.Object,
                _unitOfWork.Object,
                _logger.Object,
                _mapper.Object);
        }

        [Fact]
        public async Task PublishMessage_AllPostsPublished_MarksPublishedAndReturnsCount()
        {
            var posts = new List<PostPendingPublishDTO> { new() { Id = 1 }, new() { Id = 2 } };
            _postPendingRepository.Setup(c => c.GetPostsPendingNotPublishedBatch(It.IsAny<CancellationToken>())).ReturnsAsync(posts);
            _publishEndpoint.Setup(c => c.Publish(
                It.IsAny<PostSubmittedForModeration>(), 
                It.IsAny<IPipe<PublishContext<PostSubmittedForModeration>>>(), 
                It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            _postPendingRepository.Setup(c => c.UpdateStatusPublishedPosts(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new HashSet<int> { 1, 2 });

            var count = await _publisherLogic.PublishMessage();

            Assert.Equal(2, count);
            _postPendingRepository.Verify(c => c.UpdateStatusPublishedPosts(
                It.Is<IReadOnlyCollection<int>>(ids => ids.Count == 2 && ids.Contains(1) && ids.Contains(2)),
                It.IsAny<CancellationToken>()), Times.Once);
            _postPendingRepository.Verify(c => c.IncrementRetryCount(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task PublishMessage_UsesStoredMessageId()
        {
            var post =  new PostPendingPublishDTO() { Id = 1, MessageId = Guid.NewGuid() };
            var message = new PostSubmittedForModeration();
            var context = new Mock<PublishContext<PostSubmittedForModeration>>();

            _mapper.Setup(c => c.Map<PostSubmittedForModeration>(post)).Returns(message);
            context.SetupProperty(c => c.MessageId);
            _postPendingRepository.Setup(c => c.GetPostsPendingNotPublishedBatch(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<PostPendingPublishDTO> { post });
            _publishEndpoint.Setup(c => c.Publish(
                message, 
                It.IsAny<IPipe<PublishContext<PostSubmittedForModeration>>>(), 
                It.IsAny<CancellationToken>()))
                .Returns((PostSubmittedForModeration msg, IPipe<PublishContext<PostSubmittedForModeration>> pipe, CancellationToken token) =>
            pipe.Send(context.Object));
            _postPendingRepository.Setup(c => c.UpdateStatusPublishedPosts(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new HashSet<int> { 1 });

            var count = await _publisherLogic.PublishMessage();

            Assert.Equal(1, count);
            Assert.Equal(post.MessageId, context.Object.MessageId);
        }

        [Fact]
        public async Task PublishMessage_OnePublishFails_IncrementsRetryOnlyForFailed()
        {
            var post1 = new PostPendingPublishDTO { Id = 1 };
            var post2 = new PostPendingPublishDTO { Id = 2 };
            var message1 = new PostSubmittedForModeration();
            var message2 = new PostSubmittedForModeration();

            _postPendingRepository.Setup(c => c.GetPostsPendingNotPublishedBatch(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<PostPendingPublishDTO> { post1, post2 });
            _mapper.Setup(c => c.Map<PostSubmittedForModeration>(post1)).Returns(message1);
            _mapper.Setup(c => c.Map<PostSubmittedForModeration>(post2)).Returns(message2);
            _publishEndpoint.Setup(c => c.Publish(
                message1, 
                It.IsAny<IPipe<PublishContext<PostSubmittedForModeration>>>(), 
                It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            _publishEndpoint.Setup(c => c.Publish(
                message2, 
                It.IsAny<IPipe<PublishContext<PostSubmittedForModeration>>>(), 
                It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("Брокер недоступен"));
            _postPendingRepository.Setup(c => c.UpdateStatusPublishedPosts(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new HashSet<int> { 1 });

            var count = await _publisherLogic.PublishMessage();

            Assert.Equal(1, count);
            _postPendingRepository.Verify(c => c.IncrementRetryCount(2, It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
            _postPendingRepository.Verify(c => c.IncrementRetryCount(1, It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
            _postPendingRepository.Verify(c => c.UpdateStatusPublishedPosts(
                It.Is<IReadOnlyCollection<int>>(ids => ids.Count == 1 && ids.Contains(1)),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task PublishMessage_EmptyBatch_DoesNotChangeStatusesAndReturnsZero()
        {
            _postPendingRepository.Setup(c => c.GetPostsPendingNotPublishedBatch(It.IsAny<CancellationToken>())).ReturnsAsync(new List<PostPendingPublishDTO>());

            var count = await _publisherLogic.PublishMessage();

            Assert.Equal(0, count);
            _postPendingRepository.Verify(c => c.IncrementRetryCount(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
            _postPendingRepository.Verify(c => c.UpdateStatusPublishedPosts(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
