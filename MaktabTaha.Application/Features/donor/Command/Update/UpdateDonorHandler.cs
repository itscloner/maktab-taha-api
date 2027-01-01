using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MediatR;

namespace MaktabTaha.Application.Features.donor.Command.Update
{
    public class UpdateDonorHandler : IRequestHandler<UpdateDonorCommand, OperationResult<Donor>>
    {
        private readonly IDonorRepository _repository;
        private readonly IMapper _mapper;

        public UpdateDonorHandler(IDonorRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<OperationResult<Donor>> Handle(UpdateDonorCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<Donor>();
            var donor = await _repository.FirstOrDefault(x => x.Id == request.Id);
            if (donor == null) return operation.Failure("خیر یافت نشد");

            if (request.NationalCode != null)
            {
                var donorCodeNational = await _repository.Exists(x => x.NationalCode == request.NationalCode);
                if (donorCodeNational) return operation.Failure("این کد ملی موجود میباشد");
            }


            _mapper.Map(request, donor);
            donor.UpdatedDate = DateTime.Now;
            await _repository.Update(donor);

            return operation.Succedded(donor);
        }
    }
}
