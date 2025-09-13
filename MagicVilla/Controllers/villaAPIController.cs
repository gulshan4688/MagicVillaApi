using MagicVilla_API.Data;
using MagicVilla_API.Models;
using MagicVilla_API.Models.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.JsonPatch.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace MagicVilla_API.Controllers {

    [Route("api/villaAPI")]
    [ApiController]
    public class villaAPIController : ControllerBase {
        
        private readonly ApplicationDbContext _db;
        public villaAPIController(ApplicationDbContext db) {
            _db = db;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<VillaDto>> GetVillas() {

            return Ok(_db.TableVilla);            
        }
        // Now what if we want to get only one villa by its ID
        [HttpGet("{id}" , Name = "getVillaById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<VillaDto> getVillaById(int id) {
            if(id == 0) {
                return BadRequest();
            }
            var villa = _db.TableVilla.FirstOrDefault(v => v.Id == id);
            if(villa == null) {
                return NotFound();
            }
            return Ok(villa);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<VillaDto> CreateVilla([FromBody]VillaDto villa) {

            if(_db.TableVilla.FirstOrDefault( v => v.Name.ToLower() == villa.Name.ToLower()) != null) {
                ModelState.AddModelError("Custom Error", "Villa Exists Already");
                return BadRequest(ModelState);
            }
            if (villa == null) {
                return BadRequest();
            } 
            if(villa.Id > 0) { 
                return StatusCode(StatusCodes.Status200OK);
            }

            //villa.Id = VillaStore.villaList.OrderByDescending(v  => v.Id).FirstOrDefault().Id +1;
            //// villa ke store mei villaList me jao aur ids ko descending me order kro jisse sabse badi id upar aa jayegi fir FirstorDefault method ki help se sabse jo upar id hai usko ek plus krdo aur milg gayi new id
            //VillaStore.villaList.Add(villa);

            Villa model_Villa = new()
            {
                Name = villa.Name,
                Id = villa.Id,
                Amenity = villa.Amenity,
                Details = villa.Details,
                Occupancy = villa.Occupancy,
                Rate = villa.Rate,
                Sqft = villa.Sqft,
                ImageUrl = villa.ImageUrl
            };
            _db.TableVilla.Add(model_Villa); // the table is based on villa.cs and here  we are using villaDto so we need to create a model above
            _db.SaveChanges();
            
            return CreatedAtRoute("getVillaById", new { id = villa.Id}, villa); // gives the location where this was created
        }

        [HttpDelete("{id}", Name = "DeleteVilla")]
        public IActionResult DeleteVilla(int id) { 
            var villa = _db.TableVilla.FirstOrDefault(v => v.Id == id);
            if(villa == null) {
                return NotFound();
            }
            
            _db.TableVilla.Remove(villa);
            _db.SaveChanges();
            return Ok(villa.Id);
        }

        [HttpPut("{id}", Name = "UpdateVilla")]
        public ActionResult<VillaDto> UpdateVilla(int id, [FromBody] VillaDto villaObj) {
            // we need villa so that we check for NUll and id to match for villa object id 
            if (villaObj == null || id != villaObj.Id) {
                return BadRequest();
            }
            //var villa = villaStore.VillaList.FirstOrDefault(v => v.Id == id  );     
            //villa.Name = villaObj.Name;
            //villa.Occupancy = villaObj.Occupancy;
            //villa.Sqft = villaObj.Sqft;

            Villa model_Villa = new()
            {
                Name = villaObj.Name,
                Id = villaObj.Id,
                Amenity = villaObj.Amenity,
                Details = villaObj.Details,
                Occupancy = villaObj.Occupancy,
                Rate = villaObj.Rate,
                Sqft = villaObj.Sqft,
                ImageUrl = villaObj.ImageUrl
            };
            _db.TableVilla.Update(model_Villa);
            _db.SaveChanges();

            return Ok(villaObj);

        }

        [HttpPatch("{id}", Name = "UpdatePartialVilla")]
        [Consumes("application/json-patch+json")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult UpdatePartialVilla(int id, [FromBody] JsonPatchDocument<VillaDto> patchDto)
    {
        if (patchDto == null || id == 0) return BadRequest();
    
        var villa = _db.TableVilla.FirstOrDefault(v => v.Id == id);
            // map the tracked entity -> DTO
            var villaDto = new VillaDto
            {
                Id = villa.Id,
                Name = villa.Name,
                Amenity = villa.Amenity,
                Details = villa.Details,
                Occupancy = villa.Occupancy,
                Rate = villa.Rate,
                Sqft = villa.Sqft,
                ImageUrl = villa.ImageUrl
            };
            // ################################################################################ just to chek the push
            // apply patch to DTO and validate
            patchDto.ApplyTo(villaDto, ModelState);
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // copy patched values back into the tracked entity (do NOT create/attach a new Villa)
            villa.Name = villaDto.Name;
            villa.Amenity = villaDto.Amenity;
            villa.Details = villaDto.Details;
            villa.Occupancy = villaDto.Occupancy;
            villa.Rate = villaDto.Rate;
            villa.Sqft = villaDto.Sqft;
            villa.ImageUrl = villaDto.ImageUrl;

            _db.SaveChanges();
            if (!ModelState.IsValid) return BadRequest(ModelState);
    
        return NoContent();
    }
    }
}
