using Hakeemhikmat.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Hakeemhikmat.Controllers
{

    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class RatingController : ApiController

    {
        HakeemhikmatAppEntities3 db = new HakeemhikmatAppEntities3();
        //[HttpPost]
        //public HttpResponseMessage RateNuskha(int nushkaid,int userid,string comment ,int rate)

        //{
        //    try
        //    {
        //        Rate r=new Rate();
        //        r.nuskha_id=nushkaid;
        //        r.user_id = userid;
        //        r.comment = comment;
        //        r.rating = rate;

        //        db.Rates.Add(r);
        //        db.SaveChanges ();


        //        return Request.CreateResponse(System.Net.HttpStatusCode.OK);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(System.Net.HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}
        [HttpPost]
        public HttpResponseMessage RateNuskha2(int nushkaid, int userid, int rate)

        {
            try
            {
                Rate r = new Rate();
                r.nuskha_id = nushkaid;
                r.user_id = userid;
                r.rating = rate;

                db.Rates.Add(r);
                db.SaveChanges();


                return Request.CreateResponse(System.Net.HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(System.Net.HttpStatusCode.InternalServerError, ex.Message);
            }
        }



        [HttpGet]
        public HttpResponseMessage SeeRating(string name)
        {
            try
            {
                var query = db.Nuskhas
     .Join(db.Rates, nuskha => nuskha.id, rate => rate.nuskha_id, (nuskha, rate) => new { nuskha, rate })
     .Join(db.Users, x => x.rate.user_id, user => user.id, (x, user) => new
     {
         nuskha_name = x.nuskha.name,
         user.name,
         x.rate.comment,
         x.rate.rating
     })
     .Where(x => x.nuskha_name == name);

                return Request.CreateResponse(System.Net.HttpStatusCode.OK, query.ToList());
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(System.Net.HttpStatusCode.InternalServerError, ex.Message);
            }
        }


    }
}
