using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Personal_Blog_Api1.Data;
using Personal_Blog_Api1.Models;
using Personal_Blog_Api1.Models.Entity;
using System.Data;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Personal_Blog_Api1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class Admin_Api_Controller : ControllerBase
    {
        private ApplicationDbContext _dbContext;
        private IConfiguration _configuration;
        public Admin_Api_Controller(ApplicationDbContext _dbContext, IConfiguration _configuration)
        {
            this._dbContext = _dbContext;
            this._configuration = _configuration;
        }


        [HttpGet("Admin-View")]
        public IActionResult ShowArticleTitle()
        {
            string[] listacolumnas = null;
           

            using (SqlConnection sqlConnection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                sqlConnection.Open();

                string query = "SELECT ArticleTitle FROM addNewArticleEntities";

                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(query, sqlConnection);
                DataTable dataTable = new DataTable();

                sqlDataAdapter.Fill(dataTable);

                listacolumnas = dataTable.AsEnumerable().Select(x => x.Field<string>("ArticleTitle")).ToArray<string>();

            }

            return Ok(listacolumnas);
        }




        [HttpPost("New-Article")]
        public IActionResult AddNewArticle(AddNewArticleDto article)
        {
            Console.WriteLine("I'm In");
            Guid id = Guid.NewGuid();
            var T_article = new AddNewArticleEntity()
            {
                Id = id,
                ArticleTitle = article.ArticleTitle,
                Date = article.Date,
                Content = article.Content
            };

            _dbContext.addNewArticleEntities.Add(T_article);
            _dbContext.SaveChanges();

            return Ok("New Article Added !");
        }



        // study patch !!
        [HttpPatch("{Id}/Update-Article")]
        public IActionResult UpdateNewArticle([FromBody]JsonPatchDocument<AddNewArticleEntity> patchDoc , [FromRoute] Guid Id)
        {

            if (patchDoc == null)
                return BadRequest(ModelState);

            var T_article = _dbContext.addNewArticleEntities.Find(Id);

            if (T_article is null)
                return NotFound();

            patchDoc.ApplyTo(T_article, ModelState);
            _dbContext.SaveChanges();

            return Ok("Article Updated !");
        }




        [HttpDelete("{Id}/Delete-Article")]
        public IActionResult DeleteArticle(Guid Id)
        {
            AddNewArticleEntity ArticleToRemove = _dbContext.addNewArticleEntities.Find(Id)!;

            if (ArticleToRemove is null)
                return NotFound();

            _dbContext.Entry(ArticleToRemove).State = EntityState.Deleted;

            //_dbContext.addNewArticleEntities.Remove(ArticleToRemove);
            _dbContext.SaveChanges();

            return Ok("Article Deleted !");
        }


    }
}
