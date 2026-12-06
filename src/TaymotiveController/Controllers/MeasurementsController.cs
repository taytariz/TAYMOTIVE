using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class MeasurementsController
    {
        private readonly IMeasurementRepository repository;

        // Constructor para MySQL.
        public MeasurementsController()
            : this(new MeasurementRepository())
        {
        }

        // Compatibilidad temporal con Windows Forms.
        public MeasurementsController(string filePath)
            : this(new FileMeasurementRepository(filePath))
        {
        }

        // Inyeccion de dependencias.
        public MeasurementsController(
            IMeasurementRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository));
        }

        public List<Measurement> GetMeasurements()
        {
            return repository.GetMeasurements();
        }

        public List<Measurement> GetMeasurementsByUser(
            int userId)
        {
            if (userId <= 0)
            {
                return new List<Measurement>();
            }

            return repository
                .GetMeasurementsByUser(userId)
                .OrderByDescending(
                    m => m.MeasurementDate)
                .ToList();
        }

        public Measurement? GetMeasurementById(int id)
        {
            return repository.GetMeasurementById(id);
        }

        public bool RegisterMeasurement(
            int userId,
            DateTime measurementDate,
            double weight,
            double height)
        {
            if (!IsValidMeasurement(
                userId, weight, height))
            {
                return false;
            }

            Measurement measurement = new Measurement(
                0,
                userId,
                measurementDate,
                weight,
                height
            );

            return repository.AddMeasurement(measurement);
        }

        public bool UpdateMeasurement(
            int id,
            int userId,
            DateTime measurementDate,
            double weight,
            double height)
        {
            if (id <= 0 ||
                !IsValidMeasurement(
                    userId, weight, height))
            {
                return false;
            }

            Measurement? measurement =
                repository.GetMeasurementById(id);

            if (measurement == null)
            {
                return false;
            }

            measurement.UserId = userId;

            measurement.MeasurementDate =
                measurementDate;

            measurement.Weight = weight;

            measurement.Height = height;

            measurement.BMI =
                measurement.CalculateBMI();

            return repository.UpdateMeasurement(
                measurement);
        }

        public bool DeleteMeasurement(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            return repository.DeleteMeasurement(id);
        }

        private static bool IsValidMeasurement(
            int userId,
            double weight,
            double height)
        {
            return userId > 0 &&
                   double.IsFinite(weight) &&
                   double.IsFinite(height) &&
                   weight > 0 &&
                   height > 0 &&
                   double.IsFinite(
                       weight / (height * height)) &&
                   weight / (height * height) > 0;
        }
    }
}