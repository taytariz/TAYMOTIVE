using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class ReportsController
    {
        private readonly IUserRepository userRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly IMeasurementRepository measurementRepository;
        private readonly IVisitRepository visitRepository;
        private readonly IRoutineRepository routineRepository;

        // Constructor para MySQL.
        public ReportsController()
            : this(
                new UserRepository(),
                new TrainerRepository(),
                new MeasurementRepository(),
                new VisitRepository(),
                new RoutineRepository())
        {
        }

        // Compatibilidad temporal con Windows Forms.
        public ReportsController(
            string usersPath,
            string trainersPath,
            string measurementsPath,
            string visitsPath)
            : this(
                new FileUserRepository(usersPath),
                new FileTrainerRepository(trainersPath),
                new FileMeasurementRepository(measurementsPath),
                new FileVisitRepository(visitsPath),
                new FileRoutineRepository(usersPath))
        {
        }

        // Inyeccion de dependencias.
        public ReportsController(
            IUserRepository userRepository,
            ITrainerRepository trainerRepository,
            IMeasurementRepository measurementRepository,
            IVisitRepository visitRepository,
            IRoutineRepository routineRepository)
        {
            this.userRepository = userRepository
                ?? throw new ArgumentNullException(
                    nameof(userRepository));

            this.trainerRepository = trainerRepository
                ?? throw new ArgumentNullException(
                    nameof(trainerRepository));

            this.measurementRepository = measurementRepository
                ?? throw new ArgumentNullException(
                    nameof(measurementRepository));

            this.visitRepository = visitRepository
                ?? throw new ArgumentNullException(
                    nameof(visitRepository));

            this.routineRepository = routineRepository
                ?? throw new ArgumentNullException(
                    nameof(routineRepository));
        }

        // Obtener resumen general del gimnasio.
        public GeneralReport GetGeneralReport()
        {
            return new GeneralReport
            {
                TotalUsers =
                    userRepository.GetUsers().Count,

                TotalTrainers =
                    trainerRepository.GetTrainers().Count,

                TotalRoutines =
                    routineRepository.GetRoutines().Count,

                TotalMeasurements =
                    measurementRepository.GetMeasurements().Count,

                TotalVisits =
                    visitRepository.GetVisits().Count
            };
        }

        // Obtener los 10 usuarios con mas visitas.
        public List<UserVisitReport> GetTopVisitors(
            DateTime startDate,
            DateTime endDate)
        {
            return GetUserVisitReports(startDate, endDate)
                .OrderByDescending(report => report.TotalVisits)
                .ThenBy(report => report.UserName)
                .ThenBy(report => report.UserId)
                .Take(10)
                .ToList();
        }

        // Obtener los 10 usuarios con menos visitas.
        public List<UserVisitReport> GetLeastVisitors(
            DateTime startDate,
            DateTime endDate)
        {
            return GetUserVisitReports(startDate, endDate)
                .OrderBy(report => report.TotalVisits)
                .ThenBy(report => report.UserName)
                .ThenBy(report => report.UserId)
                .Take(10)
                .ToList();
        }

        // Obtener estadisticas de visitas por usuario.
        private List<UserVisitReport> GetUserVisitReports(
            DateTime startDate,
            DateTime endDate)
        {
            if (startDate.Date > endDate.Date)
            {
                return new List<UserVisitReport>();
            }

            List<User> users = userRepository.GetUsers()
                .Where(user =>
                    user.Role == "User" &&
                    user.IsActive)
                .ToList();

            List<Visit> visits =
                GetVisitsByDate(startDate, endDate);

            var visitCounts = visits
                .GroupBy(visit => visit.UserId)
                .ToDictionary(
                    group => group.Key,
                    group => group.Count());

            return users
                .Select(user => new UserVisitReport
                {
                    UserId = user.Id,

                    UserName = user.Name,

                    TotalVisits = visitCounts.TryGetValue(
                        user.Id,
                        out int count)
                        ? count
                        : 0
                })
                .ToList();
        }

        // Obtener visitas por tipo de clase.
        public List<ClassReport> GetVisitsByClass(
            DateTime startDate,
            DateTime endDate)
        {
            List<Visit> visits =
                GetVisitsByDate(startDate, endDate);

            return visits
                .GroupBy(visit => visit.ClassName)
                .Select(group => new ClassReport
                {
                    ClassName = group.Key,

                    TotalVisits = group.Count()
                })
                .OrderByDescending(report => report.TotalVisits)
                .ThenBy(report => report.ClassName)
                .ToList();
        }

        // Obtener historial de mediciones de un usuario.
        public List<Measurement> GetUserMeasurements(
            int userId,
            DateTime startDate,
            DateTime endDate)
        {
            if (userId <= 0 ||
                startDate.Date > endDate.Date)
            {
                return new List<Measurement>();
            }

            return measurementRepository
                .GetMeasurementsByUser(userId)
                .Where(measurement =>
                    measurement.MeasurementDate.Date >=
                        startDate.Date &&
                    measurement.MeasurementDate.Date <=
                        endDate.Date)
                .OrderBy(measurement =>
                    measurement.MeasurementDate)
                .ThenBy(measurement => measurement.Id)
                .ToList();
        }

        // Calcular cambio de peso de un usuario.
        public double GetWeightChange(
            int userId,
            DateTime startDate,
            DateTime endDate)
        {
            List<Measurement> measurements =
                GetUserMeasurements(
                    userId,
                    startDate,
                    endDate);

            if (measurements.Count < 2)
            {
                return 0;
            }

            double initialWeight =
                measurements[0].Weight;

            double finalWeight =
                measurements[measurements.Count - 1].Weight;

            return finalWeight - initialWeight;
        }

        // Obtener las ultimas cinco rutinas.
        public List<Routine> GetLastFiveRoutines(int userId)
        {
            if (userId <= 0)
            {
                return new List<Routine>();
            }

            return routineRepository
                .GetRoutinesByUser(userId)
                .OrderByDescending(routine => routine.StartDate)
                .ThenByDescending(routine => routine.Id)
                .Take(5)
                .ToList();
        }

        // Obtener visitas dentro de un rango de fechas.
        private List<Visit> GetVisitsByDate(
            DateTime startDate,
            DateTime endDate)
        {
            if (startDate.Date > endDate.Date)
            {
                return new List<Visit>();
            }

            return visitRepository.GetVisits()
                .Where(visit =>
                    visit.VisitDate.Date >= startDate.Date &&
                    visit.VisitDate.Date <= endDate.Date)
                .ToList();
        }
    }

    // Resumen general.
    public class GeneralReport
    {
        public int TotalUsers { get; set; }

        public int TotalTrainers { get; set; }

        public int TotalRoutines { get; set; }

        public int TotalMeasurements { get; set; }

        public int TotalVisits { get; set; }
    }

    // Estadisticas de visitas por usuario.
    public class UserVisitReport
    {
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public int TotalVisits { get; set; }
    }

    // Estadisticas de clases.
    public class ClassReport
    {
        public string ClassName { get; set; } = string.Empty;

        public int TotalVisits { get; set; }
    }
}