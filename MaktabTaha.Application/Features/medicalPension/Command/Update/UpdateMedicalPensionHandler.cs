using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPension.Command.Update
{
    public class UpdateMedicalPensionHandler : IRequestHandler<UpdateMedicalPensionCommand, OperationResult<MedicalPension>>
    {
        private readonly IMedicalPensionRepository _medicalPensionRepository;
        private readonly IMapper _mapper;

        public UpdateMedicalPensionHandler(IMedicalPensionRepository medicalPensionRepository, IMapper mapper)
        {
            _medicalPensionRepository = medicalPensionRepository;
            _mapper = mapper;
        }

        public async Task<OperationResult<MedicalPension>> Handle(UpdateMedicalPensionCommand request, CancellationToken cancellationToken)
        {

            var operation = new OperationResult<MedicalPension>();
            var medical = await _medicalPensionRepository.FirstOrDefault(x => x.Id == request.Id);
            if (medical == null) return operation.Failure("مستمری درمان یافت نشد");

            _mapper.Map(request, medical);
            await _medicalPensionRepository.Update(medical);
            return operation.Succedded(medical);
        }
    }
}
