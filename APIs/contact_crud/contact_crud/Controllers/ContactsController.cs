using contact_crud.Data;
using contact_crud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace contact_crud.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    // In this API project,Firstly i used the UseInMemory package , that's why we don't need to create any DB in SQL ........using Inmemory package we can work totaly CRUD.
   // when it was working with USEINMEMORY, then i did with sqlserver....
    public class ContactsController : Controller
    {
        private readonly ContactApiDBContext dBContext;

        public ContactsController(ContactApiDBContext dBContext)
        {
            this.dBContext = dBContext;
        }
        [Route("GetContacts")]
        [HttpGet]
        public async Task<IActionResult> GetContacts()
        {
           return Ok( await dBContext.Contacts.ToListAsync());
            
        }
        [Route("GetContactById/{id:guid}")]
        [HttpGet]
        public async Task<IActionResult> GetContactById([FromRoute] Guid id)
        {
            var contacts =await dBContext.Contacts.FindAsync(id);
            if (contacts==null)
            {
                return NotFound();
            }
            return Ok(contacts);

        }
        [Route("AddContacts")]
        [HttpPost]
        public async Task<IActionResult> AddContacts(AddContactRequest addContactRequest)
        {
            var contact  = new Contact()
            {
                Id = Guid.NewGuid(),
                FullName = addContactRequest.FullName,
                Email = addContactRequest.Email,
                Phone = addContactRequest.Phone,
                Address = addContactRequest.Address

            };
           await dBContext.Contacts.AddAsync(contact);
            await dBContext.SaveChangesAsync();
            return Ok(contact);


        }
        [Route("UpdateContactById/{id:guid}")]
        [HttpPut]
        public async Task<IActionResult> UpdateContactById([FromRoute] Guid id,UpdateContactRequest updateContactRequest)
        {
            var contacts = await dBContext.Contacts.FindAsync(id); 
            if (contacts != null)
            {
                contacts.FullName = updateContactRequest.FullName;
                contacts.Email = updateContactRequest.Email;
                contacts.Phone = updateContactRequest.Phone;
                contacts.Address = updateContactRequest.Address;
                await dBContext.SaveChangesAsync();
                return Ok(contacts);
            }
            
            return BadRequest();


        }
        [Route("DeleteContactById/{id:guid}")]
        [HttpDelete]
        public async Task<IActionResult> DeleteContactById([FromRoute] Guid id)
        {
            var contacts = await dBContext.Contacts.FindAsync(id);
            if (contacts != null)
            {
                  dBContext.Remove(contacts);
                await dBContext.SaveChangesAsync();
                return Ok(contacts);
            }

            return BadRequest();


        }
    }
}
