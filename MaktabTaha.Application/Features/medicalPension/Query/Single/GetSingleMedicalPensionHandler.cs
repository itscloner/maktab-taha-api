using AutoMapper;
using MaktabTaha.Application.DTO_s.medicalPension.Single;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPension.Query.Single
{
    public class GetSingleMedicalPensionHandler : IRequestHandler<GetSingleMedicalPensionCommand, OperationResult<SingleMedicalPensionDTO>>
    {
        private readonly IMedicalPensionRepository _medicalPensionRepository;
        private readonly IMapper _mapper;

        public GetSingleMedicalPensionHandler(IMedicalPensionRepository medicalPensionRepository, IMapper mapper)
        {
            _medicalPensionRepository = medicalPensionRepository;
            _mapper = mapper;
        }

        public async Task<OperationResult<SingleMedicalPensionDTO>> Handle(GetSingleMedicalPensionCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<SingleMedicalPensionDTO>();
            var medical = await _medicalPensionRepository.FirstOrDefault(x => x.Id == request.Id);
            if (medical == null) return operation.Failure("مستمری درمان یافت نشد");

            var mappedData = _mapper.Map<SingleMedicalPensionDTO>(medical);
            return operation.Succedded(mappedData);

        }
    }
}
