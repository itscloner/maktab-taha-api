using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPension.Command.Delete
{
    public class DeleteMedicalPensionHandler : IRequestHandler<DeleteMedicalPensionCommand, OperationResult<bool>>
    {
        private readonly IMedicalPensionRepository _medicalPensionRepository;

        public DeleteMedicalPensionHandler(IMedicalPensionRepository medicalPensionRepository)
        {
            _medicalPensionRepository = medicalPensionRepository;
        }

        public async Task<OperationResult<bool>> Handle(DeleteMedicalPensionCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<bool>();
            var medical = await _medicalPensionRepository.FirstOrDefault(x => x.Id == request.Id);
            if (medical == null) return operation.Failure("مستمری درمان یافت نشد");

            await _medicalPensionRepository.Delete(medical);
            return operation.Succedded(true);

        }
    }
}
