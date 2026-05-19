using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Contract.TaskFiles;
using Core.Const;
using Core.Exceptions;
using Domain.TaskFiles;
using SqlServ4r.Repository.TaskFiles;
using SqlServ4r.Repository.Users;

namespace Application.TaskFiles
{
    public class TaskFileService : ServiceBase,ITaskFileService
    {
          private readonly TaskFileRepository _taskFileRepository;
        private readonly UserRepository _userRepository;


        public TaskFileService(TaskFileRepository taskFileRepository,UserRepository userRepository)
        {
            _taskFileRepository = taskFileRepository;
            _userRepository = userRepository;
        }


        public async Task<TaskFileDto> CreateAsync(CreateUpdateTaskFileDto input)
        {
            var taskFile = ObjectMapper.Map<CreateUpdateTaskFileDto, TaskFile>(input);
            await _taskFileRepository.AddAsync(taskFile);
            return ObjectMapper.Map<TaskFile,TaskFileDto>(taskFile);
        }

        public async Task<TaskFileDto> UpdateAsync(CreateUpdateTaskFileDto input, Guid id)
        {

            var item = await _taskFileRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            var taskFile = ObjectMapper.Map(input,item);
             await _taskFileRepository.UpdateAsync(taskFile);
            return ObjectMapper.Map<TaskFile,TaskFileDto>(taskFile);
        }



        public async Task DeleteAsync(Guid id)
        {
            var item = await _taskFileRepository.FirstOrDefaultAsync(x => x.Id == id);
            
            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _taskFileRepository.Remove(item);
        }

        public async Task<List<TaskFileDto>> GetListAsync()
        {
            var taskFiles = await _taskFileRepository.ToListAsync();
            return ObjectMapper.Map<List<TaskFile>, List<TaskFileDto>>(taskFiles);
        }
        
        
    }
}