using ClinicManagementBLLibrary.Interfaces;
using ClinicManagementDALLibrary;
using ClinicManagementModelsLibrary;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicManagementBLLibrary
{
    public class AdminService : IAdminServices
    {
        readonly DoctorService _doctorService;
        readonly SpecialityService _specialityService;
        readonly PatientService _patientService;
        readonly AppointmentRepository _appointmentRepository;

        public AdminService(DoctorService doctorService, SpecialityService specialityService, PatientService patientService, AppointmentRepository appointmentRepository)
        {
            _doctorService = doctorService ?? throw new ArgumentNullException(nameof(doctorService));
            _specialityService = specialityService ?? throw new ArgumentNullException(nameof(specialityService));
            _patientService = patientService ?? throw new ArgumentNullException(nameof(patientService));
            _appointmentRepository = appointmentRepository ?? throw new ArgumentNullException(nameof(appointmentRepository));
        }

        

        public Patient Add(Patient patient)
        {
            var patientService = _patientService;
            return patientService.Add(patient);
        }
        public Patient getPatientById(int id)
        {
            var patientService = _patientService;
            return patientService.GetPatientById(id);
        }


        public Appointment AddAppointment(Appointment appointment)
        {
            var appointmentService = _patientService;
            return appointmentService.AddAppointment(appointment);
        }

        public bool AddDoctor(Doctor doctor)
        {
            var doctorService = _doctorService;
            return doctorService.AddDoctor(doctor);
        }

        public bool AddSpeciality(Speciality speciality)
        {
            return _specialityService.AddSpeciality(speciality);
        }

        public List<Appointment> GetAllAppointments(int userid)
        {
            var appointments = _doctorService.GetAllAppointments(userid);
            return appointments;
        }

        public List<Doctor> GetAllDoctors()
        {
            var doctors = _doctorService.GetAllDoctors();
            return doctors;
        }

        public List<Patient> GetAllPatients()
        {
            var patients = _patientService.GetAllPatients();
            return patients;
        }

        public List<Speciality> GetAllSpecialities()
        {
            var specialities = _specialityService.GetAllSpecialities();
            return specialities;
        }

        public Appointment? GetAppointmentById(int id)
        {
            var appointment = _doctorService.GetAppointmentById(id);
            return appointment;
        }

        public Doctor? GetDoctorById(int id)
        {
            var doctor = _doctorService.GetDoctorById(id);
            return doctor;
        }

        public List<Doctor> GetDoctorsBySpeciality(string name)
        {
            var doctors = _doctorService.GetDoctorsBySpeciality(name);
            return doctors;
        }

        public Speciality? GetSpecialityById(int id)
        {
            var speciality = _specialityService.GetSpecialityById(id);
            return speciality;
        }

        public int? GetSpecialityByName(string name)
        {
            var specialityId = _specialityService.GetSpecialityByName(name);
            return specialityId;
        }

        public bool UpdateDoctor(int id, int? experience, string? speciality)
        {
            var result = _doctorService.UpdateDoctor(id, experience, speciality);
            return result;
        }

        public Patient UpdatePhone(int patientId, string newPhone)
        {
            var result = _patientService.UpdatePhone(patientId, newPhone);
            return result;
        }

        public Patient GetPatientById(int patientId)
        {
            var patient = _patientService.GetPatientById(patientId);
            return patient;
        }

        public IEnumerable<Appointment>? GetAllAppointments()
        {
            var appointments = _doctorService.GetAllAppointments();
            return appointments;
        }
    }
}
