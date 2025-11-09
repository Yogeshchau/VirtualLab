using Microsoft.AspNetCore.Mvc;
using VirtualLab._3__Domain.ViewModel;

namespace VirtualLab._4__Repository.Interfaces
{
    public interface ILabRepository
    {
       
        public  void InsertData(LabModel labModel);

        public List<LabModel> FetchAllRecords();

        public  int  DeleteRecordById(Guid Id);

        public LabModel FetchRecordById(Guid Id);
    }

}
