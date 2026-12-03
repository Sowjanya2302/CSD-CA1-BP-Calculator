using System;
using System.Collections.Generic;
using BPCalculator;
using BPCalculator.Pages;
using Microsoft.Extensions.Logging;
using Xunit;

namespace BPCalculator.Tests
{
    public class TelemetryTests
    {
        private sealed class RecordingLogger
            : ILogger<BloodPressureModel>
        {
            public List<(LogLevel Level, string Message)> Logs
                { get; } = new();

            public IDisposable? BeginScope<TState>(TState state)
                where TState : notnull
                => null;

            public bool IsEnabled(LogLevel logLevel)
                => true;

            public void Log<TState>(
                LogLevel logLevel,
                EventId eventId,
                TState state,
                Exception? exception,
                Func<TState, Exception?, string> formatter)
            {
                Logs.Add((
                    logLevel,
                    formatter(state, exception)));
            }
        }

        [Fact]
        public void ValidSubmission_LogsInformation()
        {
            var logger = new RecordingLogger();

            var model = new BloodPressureModel(logger)
            {
                BP = new BloodPressure
                {
                    Systolic = 120,
                    Diastolic = 80
                }
            };

            model.OnPost();

            Assert.Contains(
                logger.Logs,
                log => log.Level == LogLevel.Information
                    && log.Message.Contains(
                        "calculation completed successfully"));
        }

        [Fact]
        public void InvalidSubmission_LogsWarning()
        {
            var logger = new RecordingLogger();
            var model = new BloodPressureModel(logger);

            model.ModelState.AddModelError(
                "BP.Systolic",
                "Invalid Systolic Value");

            model.OnPost();

            Assert.Contains(
                logger.Logs,
                log => log.Level == LogLevel.Warning
                    && log.Message.Contains(
                        "submission rejected"));
        }
    }
}