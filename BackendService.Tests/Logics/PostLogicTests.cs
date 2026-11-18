using BackendService.BLL.Interfaces;
using BackendService.BLL.Logics;
using BackendService.Common.DTO;
using Moq;
using Shared.Contracts.Exceptions;

namespace BackendService.Tests.Logics
{
    public class PostLogicTests
    {
        private readonly Mock<IPostRepository> _postRepository;

        private readonly IPostLogic _postLogic;

        public PostLogicTests()
        {
            _postRepository = new Mock<IPostRepository>();
            _postLogic = new PostLogic(_postRepository.Object);
        }

        [Fact]
        public async Task GetPosts_ReturnsListOfPosts()
        {
            var items = new List<PostDTO>() { new() { Id = 1 }, new() { Id = 2 }};
			PagedResult<PostDTO> fakeDTO = new()
            {
                Items = items,
                TotalCount = items.Count
            };

            _postRepository.Setup(c => c.GetPosts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(fakeDTO);

            var result = await _postLogic.GetPosts(1, 20);

            Assert.NotNull(result);
            Assert.Equal(fakeDTO.TotalCount, result.TotalCount);
        }

        [Theory]
        [InlineData(1)]
        public async Task GetPostById_ValidId_ReturnsPost(int postId)
        {
            var fakeDTO = new PostDTO { Id = postId };
            _postRepository.Setup(c => c.GetPostById(postId, It.IsAny<CancellationToken>())).ReturnsAsync(fakeDTO);

            var result = await _postLogic.GetPostById(postId);

            Assert.NotNull(result);
            Assert.Equal(postId, result.Id);
        }

        [Theory]
        [InlineData(1, "11111111-1111-1111-1111-111111111111", "11111111-1111-1111-1111-111111111111")]
        public async Task DeletePost_UserIsOwner_DeletesPost(int postId, string userIdString, string ownerUserId)
        {
            var userId = Guid.Parse(userIdString);
            var ownerId = Guid.Parse(ownerUserId);

            _postRepository.Setup(c => c.GetUserIdByPostId(postId, It.IsAny<CancellationToken>())).ReturnsAsync(ownerId);

            _postRepository.Setup(c => c.DeletePost(postId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            await _postLogic.DeletePost(postId, userId);

            _postRepository.Verify(c => c.GetUserIdByPostId(postId, It.IsAny<CancellationToken>()), Times.Once);
            _postRepository.Verify(c => c.DeletePost(postId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData(3, "11111111-1111-1111-1111-111111111111", "22222222-2222-2222-2222-222222222222")]
        public async Task DeletePost_UserIsNotOwner_ThrowsForbiddenException(int postId, string userIdString, string ownerIdString)
        {
            var userId = Guid.Parse(userIdString);
            var ownerId = Guid.Parse(ownerIdString);

            _postRepository.Setup(c => c.GetUserIdByPostId(postId, It.IsAny<CancellationToken>())).ReturnsAsync(ownerId);

            await Assert.ThrowsAsync<ForbiddenException>(async () => await _postLogic.DeletePost(postId, userId));

            _postRepository.Verify(c => c.GetUserIdByPostId(postId, It.IsAny<CancellationToken>()), Times.Once);
            _postRepository.Verify(c => c.DeletePost(postId, It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}