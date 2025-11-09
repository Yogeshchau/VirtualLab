using VirtualLab._3__Domain.ViewModel;

namespace VirtualLab._2__Service.Interface
{
    public interface IAttemptandProgress
    {

        public int InsertAttempt(AttemptModel attempt);

         public AttemptModel GetById(Guid id);

        public AttemptModel AttemptUpdate(AttemptModel updatedAttempt);
    }
}
