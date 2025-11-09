using Microsoft.AspNetCore.Mvc;
using VirtualLab._3__Domain.ViewModel;

namespace VirtualLab._2__Service.Interface
{
    public interface ILab
    {

        public void InsertData([FromBody] LabModel labModel);
        public List<LabModel> FetchAllRecords();

        public int DeleteRecordById(Guid id);

        public LabModel FetchRecordById(Guid id);


    }

}
