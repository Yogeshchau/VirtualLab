using VirtualLab._2__Service.Interface;
using VirtualLab._3__Domain.ViewModel;
using VirtualLab._4__Repository.Interfaces;

namespace VirtualLab._2__Service.Services
{
    public class AttemptandProgressServices : IAttemptandProgress
    {
        private readonly IAttemptandProgressRepository _attemptandProgressRepository;
        public AttemptandProgressServices(IAttemptandProgressRepository attemptandProgressRepository)
        {
            _attemptandProgressRepository = attemptandProgressRepository;
        }

       

        public int InsertAttempt(AttemptModel attempt)
        {

            return _attemptandProgressRepository.InsertAttempt(attempt);
        }


        public AttemptModel GetById(Guid id)
        {
          
             return _attemptandProgressRepository.GetById(id);  
        }

        public AttemptModel AttemptUpdate(AttemptModel updatedAttempt)
        {
            return _attemptandProgressRepository.AttemptUpdate(updatedAttempt);
        }
    }


}
