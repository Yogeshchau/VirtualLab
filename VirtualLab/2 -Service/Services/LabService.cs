using Microsoft.AspNetCore.Mvc;
using VirtualLab._2__Service.Interface;
using VirtualLab._3__Domain.ViewModel;
using VirtualLab._4__Repository.Interfaces;

namespace VirtualLab._2__Service.Services
{
    public class LabService : ILab
    {

        private readonly ILabRepository _labRepository;

        public LabService(ILabRepository labRepository)
        {
            _labRepository = labRepository;
        }
     
        public void InsertData(LabModel labModel)
        {
            //if (labModel.Id == Guid.Empty)
            //    labModel.Id = Guid.NewGuid();

           
            _labRepository.InsertData(labModel);
        }

      
        public List<LabModel> FetchAllRecords()
        {
            return _labRepository.FetchAllRecords();
        }

        public int DeleteRecordById(Guid id)
        {
            return _labRepository.DeleteRecordById(id);
        }

        public LabModel FetchRecordById(Guid id)
        {
            return _labRepository.FetchRecordById(id);
        }
    }
}
