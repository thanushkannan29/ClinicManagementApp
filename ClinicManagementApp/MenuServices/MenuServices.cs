using ClinicManagementBLLibrary;
using ClinicManagementBLLibrary.Exceptions;
using ClinicManagementBLLibrary.Interfaces;
using ClinicManagementDALLibrary;
using ClinicManagementDALLibrary.Interfaces;
using ClinicManagementModelsLibrary;
using Microsoft.EntityFrameworkCore.Storage;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Channels;

namespace ClinicManagementApp.MenuandServices
{
    public class MenuServices
    {
        IDoctorService doctorService;
        IPatientService patientService;
        IAppointmentService doctorAppointmentService;
        IAppointmentService patientAppointmentService;
        ISpecialityService specialityService;
        IRepository<int, Speciality>? specialityRepository;

        public MenuServices()
        {
            IRepository<int, Doctor> doctorRepository = new DoctorRepository();
            IRepository<int, Patient> patientRepository = new PatientRepository();
            IRepository<int, Appointment> appointmentRepository = new AppointmentRepository();
            // initialize and keep a reference to the speciality repository
            specialityRepository = new SpecialityRepository();
            specialityService = new SpecialityService(specialityRepository);
            doctorService = new DoctorService(doctorRepository, appointmentRepository, specialityService);
            patientService = new PatientService(patientRepository, appointmentRepository, doctorService);
            doctorAppointmentService = new DoctorService(doctorRepository, appointmentRepository, specialityService);
            patientAppointmentService = new PatientService(patientRepository, appointmentRepository, doctorService);
        }



        public virtual void MainMenu()
        {
            Console.WriteLine("Welcome to Thanush Hospital Main Menu Protal APP:");
            Console.WriteLine("1. Admin Login Protal");
            Console.WriteLine("2. Doctor Login Protal");
            Console.WriteLine("3. Patient Login Protal");
            Console.WriteLine("4. Exit the Thanush Hospital Protal APP");
        }

        public virtual void Admin_Login_Protal_Menu()
        {
            Console.WriteLine("Welcome Admin have a Nice Day Today \n Lets choice the option to do the CRUD operation ");
            Console.WriteLine("1. Add Doctor");
            Console.WriteLine("2. Add Patient");
            Console.WriteLine("3. Book Appointment");
            Console.WriteLine("4. Add Speciality");
            Console.WriteLine("5. Show all Doctors");
            Console.WriteLine("6. Show all Patients");
            Console.WriteLine("7. ListallAppoinment");
            Console.WriteLine("8. Logout Admin Protal to do to Main Menu Back");
        }
        public virtual void Doctor_Login_Protal_Menu()
        {
            Console.WriteLine("1. Doctor Dashboard");
            Console.WriteLine("2. Logout Doctor Protal to do to Main Menu Back");
            
            int choice;
            while(!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer choice:");
            }
            if (choice == 1)
            {
                Doctor_Dashboard();
            }
            else
            {
                MainMenu();
            }
        }

        public virtual void Patient_Login_Protal_Menu()
        {
            Console.WriteLine("1. Patient Dashboard");
            Console.WriteLine("2. Logout Patient Protal to do to Main Menu Back");
            int choice;
            while (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer choice:");
            }
            if (choice == 1)
            {
                Patient_Dashboard();
            }
            else
            {
                MainMenu();
            }
        }
        public virtual void Patient_Dashboard()
        {
            try
            {
                int choice;
                do

                {

                    Console.WriteLine("Welcome Patient to your Dashboard:");
                    Console.WriteLine("First let log in first");
                    Console.WriteLine("Enter your Patient ID:");
                    int patientID;
                    while (!int.TryParse(Console.ReadLine(), out patientID))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer for Patient ID:");
                    }
                    var Patient = patientService.GetPatientById(patientID);

                    Console.WriteLine($"welcome {Patient.Name}");
                    Console.WriteLine("Have a Nice day today");
                    Console.WriteLine("This is your Dashboard where you can see all your Appointments and your Patients medical details");
                    Console.WriteLine("1. View Patient Appointments");
                    Console.WriteLine("2.Update Patient details");
                    Console.WriteLine("3. Logout Patient Protal to do to Main Menu Back");
                    Console.WriteLine("Enter your choice:");

                    while (!int.TryParse(Console.ReadLine(), out choice))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer choice:");
                    }
                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine($"your all appoinment list {Patient.Name} here");
                            var appointments = patientAppointmentService.GetAllAppointments()?.Where(a => a.PatientId == patientID) ?? Enumerable.Empty<Appointment>();
                            foreach (var item in appointments)
                                Console.WriteLine($"Appoinment Number {item.AppointmnetNumber},Patient Name:{patientService.GetPatientById(item.PatientId)}, Doctor Name: {doctorService.GetDoctorById(item.DoctorId)}, Speciality Name: {specialityService.GetSpecialityById(item.DoctorId)}, Appoinment Date {item.AppointmnetDate}, Appoinment Status {item.Status}");

                            break;

                        

                        case 2:
                            Console.WriteLine($"welcome {Patient.Name}");
                            Console.WriteLine("------ Update Patient Details ------");


                            var newpatient = new Patient();
                            Console.WriteLine("Enter new Patient ID:");
                            int patientId;
                            while (!int.TryParse(Console.ReadLine(), out patientId))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid integer for Patient ID:");
                            }
                            Console.WriteLine("Enter new Patient Phone number:");
                            string phone;
                            phone = Console.ReadLine();



                            try
                            {
                                
                                patientService.UpdatePhone(patientId, phone);
                                
                                Console.WriteLine("Patient updated successfully ");

                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Update failed: " + ex.Message);
                            }

                            break;

                        case 3:
                            MainMenu();
                            break;
                        default:
                            Console.WriteLine("Inviad choice");
                            break;



                    }
                } while (choice != 3);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Add patient details error: " + ex.Message);
            }

        }

        public virtual void Doctor_Dashboard()
        {
            try
            {
                int choice;
                do

                {
                    
                    Console.WriteLine("Welcome Doctor to your Dashboard:");
                    Console.WriteLine("First let log in first");
                    Console.WriteLine("Enter your Doctor ID:");
                    int doctorId;
                    while (!int.TryParse(Console.ReadLine(), out doctorId))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer for Doctor ID:");
                    }
                    var Doctor = doctorService.GetDoctorById(doctorId);

                    Console.WriteLine($"welcome {Doctor.Name}");
                    Console.WriteLine("Have a Nice day today");
                    Console.WriteLine("This is your Dashboard where you can see all your Appointments and your Patient details");
                    Console.WriteLine("1. View Appointments");
                    Console.WriteLine("2. View Patient Details");
                    Console.WriteLine("3.Update dotor details");
                    Console.WriteLine("4. Logout Doctor Protal to do to Main Menu Back");
                    Console.WriteLine("Enter your choice:");

                    while (!int.TryParse(Console.ReadLine(), out choice))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer choice:");
                    }
                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine($"your all appoinment list {Doctor.Name} here");
                            var appointments = doctorAppointmentService.GetAllAppointments()?.Where(a => a.DoctorId == doctorId) ?? Enumerable.Empty<Appointment>();
                            foreach (var item in appointments)
                                Console.WriteLine($"Appoinment Number {item.AppointmnetNumber},Patient Name:{patientService.GetPatientById(item.PatientId)}, Doctor Name: {doctorService.GetDoctorById(item.DoctorId)}, Speciality Name: {specialityService.GetSpecialityById(item.DoctorId)}, Appoinment Date {item.AppointmnetDate}, Appoinment Status {item.Status}");

                            break;

                        case 2:
                            Console.WriteLine($"your all patient list {Doctor.Name} here");
                            var patients = doctorAppointmentService.GetAllAppointments()?.Where(a => a.DoctorId == doctorId).Select(a => a.PatientId).Distinct() ?? Enumerable.Empty<int>();
                            foreach (var item in patients)
                                Console.WriteLine(patientService.GetPatientById(item));
                            break;

                        case 3:
                            Console.WriteLine($"welcome {Doctor.Name}");
                            Console.WriteLine("------ Update Doctor Details ------");

                            
                            var newupdateDoctor = new Doctor();
                            
                            Console.WriteLine("Enter new Doctor Years of Experience:");
                            int experience;
                            while (!int.TryParse(Console.ReadLine(), out experience))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid integer for years of experience:");
                            }
                            
                            Console.WriteLine("All speciality choose new speciality if needed to change");
                            foreach (var s in specialityService.GetAllSpecialities() ?? Enumerable.Empty<Speciality>())
                            {
                                Console.WriteLine(s);
                            }
                            Console.WriteLine("Enter new specilaity name");
                            
                            string speciltyname;
                            speciltyname= Console.ReadLine();
                            
                            
                            try
                            {
                                bool result = doctorService.UpdateDoctor(doctorId, experience, speciltyname);

                                if (result)
                                    Console.WriteLine("Doctor updated successfully ");
                                else
                                    Console.WriteLine("Doctor update failed ");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Update failed: " + ex.Message);
                            }

                            break;

                        case 4:
                            MainMenu();
                            break;
                        default:
                            Console.WriteLine("Inviad choice");
                            break;



                    }
                } while (choice != 4);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Add Doctor details error: " + ex.Message);
            }
        }
        public virtual int TakeSwitchInput()
        {
            Console.WriteLine("Enter your choice:");
            int choice;
            while(!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer choice:");
            }
            return choice;

        }

        public virtual void MenuAddDoctor()
        {
            var doctor = new Doctor();
            Console.WriteLine("Enter the name of the Doctor:");
            doctor.Name = Console.ReadLine() ?? string.Empty;
            Console.WriteLine("Enter Doctor Years of Experience:");
            int experience;
            while (!int.TryParse(Console.ReadLine(), out experience))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer for years of experience:");
            }
            doctor.Experience = experience;
            Console.WriteLine("This is the list of Specialities We have in our Hostiptal choose 1 Speciaty by Enter the Specialty ID:");

            var specialities = specialityService.GetAllSpecialities() ?? Enumerable.Empty<Speciality>();
            
            if (!specialities.Any())
            {
                Console.WriteLine("No specialities available. Cannot add doctor. Please add specialities before adding doctors.");
                return;
            }

            
            Console.WriteLine("Available Specialities:");
            foreach (var s in specialities)
            {
                Console.WriteLine(s);
            }
            
            Console.WriteLine("Enter the Speciality Id to choose (must be one of the above):");
            
            int chosenSpeciality;
            while (!int.TryParse(Console.ReadLine(), out chosenSpeciality))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer for Speciality ID:");
            }

            var speciality= specialityService.GetSpecialityById(chosenSpeciality);
            doctor.SpecialityId = chosenSpeciality;

            try
            {
                doctorService.AddDoctor(doctor);
                Console.WriteLine("Doctor added successfully:");                 
                Console.WriteLine($"Name: {doctor.Name}, Experience: {doctor.Experience}, Speciality : {speciality}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to add doctor: " + ex.Message);
            }                     
        }
        public virtual void AddAppointment()
        {
            var appointment = new Appointment();
            

            Console.WriteLine("List of the Doctors who you need to Book Appointment enter that doctor ID ");
            var doctors = doctorService.GetAllDoctors() ?? Enumerable.Empty<Doctor>();
            if (!doctors.Any())
            {
                Console.WriteLine("No Doctors available. Cannot book appointment. Please add Doctors before booking appointments.");
                return;
            }
            
            foreach (var d in doctors)
            {
                Console.WriteLine($"Doctor {d.Id}: Name{d.Name},Speciliaty{specialityService.GetSpecialityById(d.SpecialityId)}");

                }
            Console.WriteLine("Enter the Doctor Id to choose (must be one of the above) based on your problem speciality:");
            int chosenDoctor;
            while (!int.TryParse(Console.ReadLine(), out chosenDoctor))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer for Speciality ID:");
            }
            appointment.DoctorId = chosenDoctor;
            Console.WriteLine("Enter the Patient ID to Book Appointment:");
            Console.WriteLine("List of All Patients:");
            var patients = patientService.GetAllPatients() ?? Enumerable.Empty<Patient>();
            if (!patients.Any())
            {
                Console.WriteLine("No patients available. Cannot book appointment. Please add patients before booking appointments.");
                return;
            }
            foreach (var p in patients)
                Console.WriteLine(p);
            Console.WriteLine("Enter the Patient ID to Book Appointment:");
            int patientId;
            while (!int.TryParse(Console.ReadLine(), out patientId))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer for Patient ID:");
            }
            appointment.PatientId = patientId;
            
            appointment.AppointmnetDate = DateTime.Now; // Set appointment date to current date/time
            appointment.Status = "Booked";
            
            try
            {
                patientService.AddAppointment(appointment);
                Console.WriteLine("Appointment added successfully:");
                Console.WriteLine($"Appoinment Number {appointment.AppointmnetNumber},Patient Name:{patientService.GetPatientById(appointment.PatientId)}, Doctor Name: {doctorService.GetDoctorById(appointment.DoctorId)}, Speciality Name: {specialityService.GetSpecialityById(appointment.DoctorId)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to add Appoinment for Patient: " + ex.Message);
            }
        }

        public virtual void MenuAddPatient()
        {
            var patient = new Patient();
            Console.WriteLine("Enter the name of the Patient:");
            patient.Name = Console.ReadLine() ?? string.Empty;
            Console.WriteLine("Enter the Phone number of the Patient:");
            patient.Phone = Console.ReadLine() ?? string.Empty;
            patient.Status = "Active"; // Set default status to Active when adding a new patient

            try
            {
                patientService.Add(patient);
                Console.WriteLine("Patient added successfully:");
                Console.WriteLine($"Name: {patient.Name}, Phone: {patient.Phone}, patient Status:{patient.Status}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to add patient: " + ex.Message);
            }
        }


        public virtual void ShowAllDoctors()
        {
            var doctor = new Doctor();
            Console.WriteLine("List of All Doctors");
            var doctors = doctorService.GetAllDoctors();
            
            
            foreach (var item in doctors)
            {
                Console.WriteLine($"Doctor ID {item.Id}, Name {item.Name}, Speclity{specialityService.GetSpecialityById(item.SpecialityId)}, Experice {item.Experience}");

            }
        }

        public virtual void ShowAllPatient()
        {
            
            
            var patient = new Patient();
            Console.WriteLine("List of All Patient");
            var patients = patientService.GetAllPatients();
            foreach(var item in patients)
            {
                Console.WriteLine($"Patient ID {item.Id}, Name {item.Name}, status of the patient {item.Status}, Patient Phone number {item.Phone}");
            }
            
        }

        public virtual void ListallAppoinment()
        {
            Console.WriteLine("List of All Appointments:");
            Appointment appointment = new Appointment();
            var appointments = patientAppointmentService.GetAllAppointments() ?? Enumerable.Empty<Appointment>();
            foreach (var item in appointments)
            {
                Console.WriteLine($"Appoinment Number {item.AppointmnetNumber},Patient Name:{patientService.GetPatientById(item.PatientId)}, Doctor Name: {doctorService.GetDoctorById(item.DoctorId)}, Speciality Name: {specialityService.GetSpecialityById(item.DoctorId)}, Appoinment Date {item.AppointmnetDate}, Appoinment Status {item.Status}");
            }
        }



        public virtual void AddSpeciality()
        {
            Console.WriteLine("Enter the name of the Speciality:");

            string? input;
            do
            {
                input = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(input))
                    Console.WriteLine("Speciality name cannot be empty. Please try again:");
            }
            while (string.IsNullOrWhiteSpace(input));

            try
            {
                var speciality = new Speciality();
                speciality.Name = input;
                specialityService.AddSpeciality(speciality);

                Console.WriteLine($"Speciality added successfully: {speciality.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while adding speciality: " + ex.Message);
            }
        }





    }
}