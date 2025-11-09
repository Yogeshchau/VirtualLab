using VirtualLab._3__Domain.ViewModel;

namespace VirtualLab._4__Repository.Interfaces
{
    public interface IAttemptandProgressRepository
    {

         public int InsertAttempt (AttemptModel model);

          public AttemptModel GetById(Guid id);

          public AttemptModel AttemptUpdate(AttemptModel updatedAttempt);

    }
}
