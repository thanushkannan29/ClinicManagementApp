using ClinicManagementModelsLibrary;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicManagementBLLibrary.Interfaces
{
    public interface IAdminServices :  IDoctorService, IAppointmentService, IPatientService, ISpecialityService
    {
      

        //public new List<Doctor> GetAllDoctors();
        //public new List<Speciality> GetAllSpecialities();
    }
}
