using ClinicManagementBLLibrary.Exceptions;
using ClinicManagementBLLibrary.Interfaces;
using ClinicManagementDALLibrary.Interfaces;
using ClinicManagementModelsLibrary;

namespace ClinicManagementBLLibrary
{
    public class SpecialityService : ISpecialityService
    {
        private readonly IRepository<int, Speciality> _repository;

        public SpecialityService(IRepository<int,Speciality> repository) 
        {
            _repository = repository;
        }

        public bool AddSpeciality(Speciality speciality)
        {
            try
            {
                var existing = _repository.GetAll();

                if (existing != null && existing.Any())
                {
                    bool duplicate = existing.Any(s =>
                        s.Name != null &&
                        s.Name.Trim().Equals(speciality.Name.Trim(), StringComparison.OrdinalIgnoreCase));

                    if (duplicate)
                        throw new Exception("Speciality with the same name already exists");
                }
            }
            catch (NoItemsInCollectionException)
            {
                // This means no items exist yet → first insert → SAFE
            }

            var result = _repository.Add(speciality);
            return result != null;
        }


        public List<Speciality> GetAllSpecialities()
        {
            var result = _repository.GetAll();
            if (result != null)
                return result.ToList();
            throw new NoItemsInCollectionException("Speciality");
        }
        
        public Speciality? GetSpecialityById(int id)
        {
            var result = _repository.Get(id);
            if(result != null)
                return result;
            throw new ItemNotFoundException(id);
        }
        

        public int? GetSpecialityByName(string name)
        {
            var specialities = _repository.GetAll();
            if (specialities == null)
                throw new NoItemsInCollectionException("Speciality");
            var speciality = specialities.FirstOrDefault(s => s.Name == name);
            if (speciality != null)
                return speciality.Id;
            throw new ItemNotFoundException();
        }
    }
}
