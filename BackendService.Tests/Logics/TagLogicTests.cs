using BackendService.BLL.Interfaces;
using BackendService.BLL.Logics;
using BackendService.Common.DTO;
using Moq;
using Shared.Contracts.Exceptions;

namespace BackendService.Tests.Logics
{
    public class TagLogicTests
    {
        private readonly Mock<ITagRepository> _tagRepository;
        private readonly ITagLogic _tagLogic;

        public TagLogicTests()
        {
            _tagRepository = new Mock<ITagRepository>();
            _tagLogic = new TagLogic(_tagRepository.Object);
        }

        [Fact]
        public async Task GetTags_ReturnsListOfTags()
        {
            var items = new List<TagEditDTO> { new() { Id = 1 }, new() { Id = 2 } };
            PagedResult<TagEditDTO> fakeDTO = new () 
            { 
                Items = items, 
                TotalCount = items.Count 
            };

            _tagRepository.Setup(c => c.GetTags(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(fakeDTO);

            var result = await _tagLogic.GetTags(1, 20);

            Assert.NotNull(result);
            Assert.Equal(fakeDTO.TotalCount, result.TotalCount);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(20)]
        public async Task GetTagById_ValidId_ReturnsTag(int tagId)
        {
            var fakeDTO = new TagEditDTO { Id = tagId };

            _tagRepository.Setup(c => c.GetTagById(tagId, It.IsAny<CancellationToken>())).ReturnsAsync(fakeDTO);

            var result = await _tagLogic.GetTagById(tagId);

            Assert.NotNull(result);
            Assert.Equal(fakeDTO.Id, result.Id);
        }

        [Theory]
        [InlineData(1000)]
        public async Task GetTagById_ValidId_ThrowsNotFoundException(int tagId)
        {
            _tagRepository.Setup(c => c.GetTagById(tagId, It.IsAny<CancellationToken>())).ReturnsAsync((TagEditDTO?)null);

            await Assert.ThrowsAsync<NotFoundException>(async() => await  _tagLogic.GetTagById(tagId));

            _tagRepository.Verify(c => c.GetTagById(tagId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData(1)]
        public async Task DeleteTag_ValidId_DeletesTag(int tagId)
        {
            _tagRepository.Setup(c => c.DeleteTag(tagId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            await _tagLogic.DeleteTag(tagId);

            _tagRepository.Verify(c => c.DeleteTag(tagId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData(1, "Test")]
        [InlineData(0, "Test")]
        public async Task SaveTag_ValidTag_ReturnsSavedTag(int tagId, string name)
        {
            var fakeDTO = new TagEditDTO { Id = tagId, Name = name };

            _tagRepository.Setup(c => c.SaveTag(fakeDTO, It.IsAny<CancellationToken>())).ReturnsAsync(fakeDTO);

            var result = await _tagLogic.SaveTag(fakeDTO);

            Assert.NotNull(result);
            Assert.Equal(fakeDTO.Id, result.Id);
        }
    }
}
