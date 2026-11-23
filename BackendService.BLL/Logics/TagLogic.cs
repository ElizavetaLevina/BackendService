using BackendService.Common.DTO;
using BackendService.BLL.Interfaces;
using Shared.Contracts.Exceptions;
using FluentValidation;
using ValidationException = Shared.Contracts.Exceptions.ValidationException;
using BackendService.BLL.Extensions;

namespace BackendService.BLL.Logics
{
    public class TagLogic(ITagRepository tagRepository, IValidator<PageRequest> validator) : ITagLogic
    {
        private readonly ITagRepository _tagRepository = tagRepository;
        private readonly IValidator<PageRequest> _validator = validator;

        public async Task<PagedResult<TagEditDTO>> GetTags(PageRequest pageRequest, CancellationToken token = default)
        {
            var result = await _validator.ValidateAsync(pageRequest, token);
            if (!result.IsValid) throw new ValidationException(result.Errors.ToErrorDictionary());

            return await _tagRepository.GetTags(pageRequest, token);
        }

        public async Task<TagEditDTO> GetTagById(int tagId, CancellationToken token = default)
        {
            if (tagId <= 0) throw new ValidationException("ID должен быть положительным целым числом");

            var tag = await _tagRepository.GetTagById(tagId, token);

            return tag is null ? throw new NotFoundException($"Тег с ID {tagId} не найден") : tag;
        }

        public async Task DeleteTag(int tagId, CancellationToken token = default)
        {
            if (tagId <= 0) throw new ValidationException("ID должен быть положительным целым числом");

			var deleted = await _tagRepository.DeleteTag(tagId, token);

			if (deleted == false) throw new NotFoundException($"Тег с ID {tagId} не найден и не может быть удалён");
        }

        public async Task<TagEditDTO> SaveTag(TagEditDTO tag, CancellationToken token = default)
        {
            if (tag.Id < 0) throw new ValidationException("ID должен быть положительным целым числом");

			return await _tagRepository.SaveTag(tag, token) ?? throw new NotFoundException($"Тег с ID {tag.Id} не найден и не может быть отредактирован");
        }
    }
}
