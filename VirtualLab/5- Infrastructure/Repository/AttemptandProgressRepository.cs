using Microsoft.EntityFrameworkCore;
using VirtualLab._2__Service.Interface;
using VirtualLab._3__Domain.ViewModel;
using VirtualLab._4__Repository.Interfaces;
using VirtualLab._5__Infrastructure.Context;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace VirtualLab._5__Infrastructure.Repository
{
    public class AttemptandProgressRepository : IAttemptandProgressRepository
    {

        private readonly ApplicationDbContext _context;

        public AttemptandProgressRepository(ApplicationDbContext context)
        {
            _context = context;
        }

      

        public int InsertAttempt(AttemptModel attempt)
        {

            foreach (var progress in attempt.progress)
            {

                     progress.AttemptId = attempt.id;

            }

                _context.Attempt.Add(attempt);
               


            return _context.SaveChanges();
        }


        public AttemptModel GetById(Guid id)
        {
            if (id == Guid.Empty)
                return null;

            // Fetch attempt including related Progress list
            var attempt = _context.Attempt
                                  .Include(a => a.progress)  // Include child records
                                  .FirstOrDefault(a => a.id == id);

            return attempt;
        }

        //public AttemptModel AttemptUpdate(AttemptModel updatedAttempt)
        //{

        //    if (updatedAttempt == null || updatedAttempt.id == Guid.Empty)
        //        return null;   // invalid data

        //    var existingAttempt = _context.Attempt
        //                      .Include(a => a.Progress)
        //                      .FirstOrDefault(a => a.id == updatedAttempt.id);

        //    if (existingAttempt == null)
        //        return null;

        //    // ✅ Update fields
        //    existingAttempt.Score = updatedAttempt.Score;
        //    existingAttempt.Status = updatedAttempt.Status;

        //    existingAttempt.Progress = updatedAttempt.Progress;

        //    _context.Attempt.Update(existingAttempt);
        //    _context.SaveChanges();

        //    return existingAttempt;      //return updated object  



        //}

        public AttemptModel AttemptUpdate(AttemptModel updatedAttempt)
        {
            var existingAttempt = _context.Attempt
                                          .Include(a => a.progress)
                                          .FirstOrDefault(a => a.id == updatedAttempt.id);

            if (existingAttempt == null)
                return null;

            existingAttempt.score = updatedAttempt.score;
            existingAttempt.status = updatedAttempt.status;
           

            // Clear old progress entries
            existingAttempt.progress.Clear();

            // Add new progress entries
            foreach (var item in updatedAttempt.progress)
            {
                item.AttemptId = existingAttempt.id;  // ✅ Link progress to attempt
                _context.Progress.Add(item);
            }

            _context.Attempt.Update(existingAttempt);
            _context.SaveChanges();

            return existingAttempt;
        }

    }
}

