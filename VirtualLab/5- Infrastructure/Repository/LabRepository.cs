using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VirtualLab._3__Domain.ViewModel;
using VirtualLab._4__Repository.Interfaces;
using VirtualLab._5__Infrastructure.Context;

namespace VirtualLab._5__Infrastructure.Repository
{
    public class LabRepository : ILabRepository
    {

        private readonly ApplicationDbContext _context;


        public LabRepository(ApplicationDbContext context)
        {
             _context= context;
            
        }



        public void InsertData(LabModel labModel)
        {
            // Steps में LabModelId set करना जरूरी है
            if (labModel.Steps != null)
            {
                foreach (var step in labModel.Steps)
                {
                    step.LabModelId = labModel.id;
                }
            }


            _context.LabTable.Add(labModel);
            _context.SaveChanges();
        }


        public List<LabModel> FetchAllRecords()
        {
            return _context.LabTable
                .Include(l => l.Steps)
                .ToList();
        }

        public int DeleteRecordById(Guid Id)
        {
            // Find the record first
            var lab = _context.LabTable.Find(Id);
            if (lab == null)
            {
                return 0; // Not found
            }

            // Remove the record
            _context.LabTable.Remove(lab);

            // Save changes and return number of affected rows
            return _context.SaveChanges();
        }

        public LabModel FetchRecordById(Guid Id)
        {
            // Check if Id is empty
            if (Id == Guid.Empty)
                return null;

            // Fetch the lab by Id along with its steps
            var lab = _context.LabTable
                              .Include(l => l.Steps)   // Load related steps
                              .FirstOrDefault(l => l.id == Id);


            return lab; // अगर कोई record नहीं मिला तो null return होगा
        }

       
    }
}
