using BookSoft.Domain.Enums;
using BookSoft.Domain.Exceptions;

namespace BookSoft.Domain.Entities
{
    // registrerer en betaling når en aftale afsluttes
    public class Transaction : AggregateRoot
    {
        public Guid PatientId { get; private set; }
        public DateTime TransactionDate { get; private set; }
        public TransactionStatus Status { get; private set; }
        public AppointmentTypeEnum AppointmentType { get; private set; }

        // det faktiske beløb patienten betalte (efter rabat)
        public decimal Amount { get; private set; }

        // alias så FinishAppointmentUseCase stadig kan bruge .cost
        public decimal cost => Amount;

        public virtual Patient? Patient { get; private set; } = null!;
        public virtual Campaign? Campaign { get; private set; } = null!;

        private Transaction() { } // ef core

        private Transaction(Guid patientId, AppointmentTypeEnum appointmentType, decimal Amount)
        {
            PatientId = patientId != Guid.Empty ? patientId : throw new DomainException("PatientId mangler.");
            AppointmentType = appointmentType;
            Amount = Amount > 0 ? Amount : throw new DomainException("Beløb skal være større end nul.");
            TransactionDate = DateTime.Now;
            Status = TransactionStatus.Completed;
        }

        // opretter en transaktion med den endelige price (inkl rabat og tillæg)
        public static Transaction Create(Guid patientId, AppointmentTypeEnum appointmentType, decimal Amount)
            => new Transaction(patientId, appointmentType, Amount);
    }
}
