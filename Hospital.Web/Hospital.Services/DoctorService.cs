using Hospital.Models;
using Hospital.Repositories.Interfaces;
using Hospital.Utilities;
using Hospital.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Services
{
    public class DoctorService : IDoctorService
    {
        private IUnitOfWork _unitOfWork;
        public DoctorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void DeleteTiming(int Id)
        {
           var model= _unitOfWork.GenericRepository<Timing>().GetById(Id);
            _unitOfWork.GenericRepository<Timing>().Delete(model);
            _unitOfWork.Save();
        }

        public PagedResult<TimingViewModel> GetAll(int pageNumber, int pageSize)
        {
            var vm = new TimingViewModel();
            int totalCount;
            List<TimingViewModel> vmList = new List<TimingViewModel>();
            try
            {
                int ExcludeRecords = (pageSize * pageNumber) - pageSize;
                var modelList = _unitOfWork.GenericRepository<Timing>().GetAll().Skip(ExcludeRecords).Take(pageSize).ToList();
                totalCount = _unitOfWork.GenericRepository<Timing>().GetAll().ToList().Count;
                vmList = ConvertModelToViewModelList(modelList);
            }
            catch (Exception)
            {

                throw;
            }

            var result = new PagedResult<TimingViewModel>
            {
                Data = vmList,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize

            };
            return result;
        }

        public IEnumerable<TimingViewModel> GetAll()
        {
            var model = _unitOfWork.GenericRepository<Timing>().GetAll().ToList();
            return ConvertModelToViewModelList(model);
        }

        public TimingViewModel GetTimingById(int TimingId)
        {
            var model = _unitOfWork.GenericRepository<Timing>().GetById(TimingId);
            return new TimingViewModel(model);    
        }

        public void AddTiming(TimingViewModel Timing)
        {
            var model = new TimingViewModel().ConvertViewModel(Timing);
            _unitOfWork.GenericRepository<Timing>().Add(model);
            _unitOfWork.Save();
        }

        public void UpdateTiming(TimingViewModel Timing)
        {
            var model = new TimingViewModel().ConvertViewModel(Timing);
            var ModelByid=_unitOfWork.GenericRepository<Timing>().GetById(model.Id);
            ModelByid.Id=Timing.Id;
            //ModelByid.DoctorId=Timing.DoctorId;
            ModelByid.Status=Timing.Status;
            ModelByid.Duration= Timing.Duration;
            ModelByid.MorningShiftStartTime=Timing.MorningShiftStartTime;
            ModelByid.MorningShiftEndTime=Timing.MorningShiftEndTime;
            ModelByid.AfternoonShiftStartTime=Timing.AfternoonShiftStartTime;
            ModelByid.AfternoonShiftEndTime=Timing.AfternoonShiftEndTime;

            _unitOfWork.GenericRepository<Timing>().Update(ModelByid);
            _unitOfWork.Save();
        }

        private List<TimingViewModel> ConvertModelToViewModelList(List<Timing> modelList)
        {
           return modelList.Select(x => new TimingViewModel(x)).ToList();
        }
    }
}
