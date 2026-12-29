using AutoMapper;
using MaktabTaha.Application.DTO_s.tasvib.Update;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MediatR;

namespace MaktabTaha.Application.Features.tasvib.Command.Update
{
    public class UpdateTasvibHandler : IRequestHandler<UpdateTasvibCommand, OperationResult<Tasvib>>
    {
        private readonly ITasvibRepository _repository;
        private readonly IMapper _mapper;

        public UpdateTasvibHandler(ITasvibRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<OperationResult<Tasvib>> Handle(UpdateTasvibCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<Tasvib>();
            var tasvib = await _repository.FirstOrDefaultWith(x => x.CaseNumber == request.CaseNumber);
            
            if (tasvib == null) return operation.Failure("فرم تصویب یافت نشد.");
            
            if (tasvib.Case.CaseStageId != 4) return operation.Failure("پرونده در مرحله تصویب نمی‌باشد");

            if (tasvib.ManagerTasvibStatusId == 2) return operation.Failure("این تصویب مورد تایید مدیر واقع شده است و امکان ویرایش ندارد.");

            _mapper.Map(request, tasvib);
            await _repository.Update(tasvib);

            return operation.Succedded(tasvib);
        }
    }
}
