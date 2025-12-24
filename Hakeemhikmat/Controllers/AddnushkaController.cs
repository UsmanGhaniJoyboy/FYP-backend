using Antlr.Runtime.Tree;
using Hakeemhikmat.Models;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Web;
using System.Web.Http;
using Newtonsoft.Json;
using System.Web.Http.Cors;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Web.Helpers;



namespace Hakeemhikmat.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class AddnushkaController : ApiController
    {
        HakeemhikmatAppEntities4 db = new HakeemhikmatAppEntities4();




        [HttpPost]

        public HttpResponseMessage AddRemedy()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                string requestedname = request["name"];

                var requestedh_id = request["h_id"];
                var requestedpublicity = request["publicity"];


                //var image_file = request.Files["image"];
                Nuskha newnushka = new Nuskha();
                {
                    newnushka.hakeem_id = int.Parse(requestedh_id);
                    //if (image_file == null)
                    //{
                    //    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image_file.FileName);
                    //    string imagePath = System.Web.HttpContext.Current.Server.MapPath("~/Content/Images/" + uniqueFileName);


                    //    image_file.SaveAs(imagePath);a
                    //    newnushka.image = uniqueFileName;
                    //}
                    newnushka.name = requestedname;
                    newnushka.publicity = requestedpublicity;

                };
                db.Nuskhas.Add(newnushka);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, newnushka.id);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }


        }
        [HttpPost]
        public HttpResponseMessage AddPerhaizdata()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                var requestNuskhaid = request["n_id"];
                var requestperhaizid = request["p_id"];



                //var image_file = request.Files["image"];
                perhaizNuskha perhaizData = new perhaizNuskha();
                {
                    perhaizData.nuskha_id = int.Parse(requestNuskhaid);
                    perhaizData.perhaiz_id = int.Parse(requestperhaizid);
                    //if (image_file == null)
                    //{
                    //    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image_file.FileName);
                    //    string imagePath = System.Web.HttpContext.Current.Server.MapPath("~/Content/Images/" + uniqueFileName);


                    //    image_file.SaveAs(imagePath);a
                    //    newnushka.image = uniqueFileName;
                    //}


                };
                db.perhaizNuskhas.Add(perhaizData);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, perhaizData.id);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }


        }




        //[HttpPost]
        //public HttpResponseMessage AddPerhaizData( int nuskha_id)
        //{

        //    var requestBody = Request.Content.ReadAsStringAsync().Result;
        //    List<int> perhaizids;
        //    try
        //    {
        //        perhaizids = JsonConvert.DeserializeObject<List<int>>(requestBody);
        //    }
        //    catch (JsonException)
        //    {
        //        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid JSON format");
        //    }
        //    // Validate input
        //    if (nuskha_id <= 0 || perhaizids == null || !perhaizids.Any())
        //    {
        //        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid input data");
        //    }
        //    try
        //    {
        //        using (var db = new HakeemhikmatAppEntities2())
        //        {
        //            // Iterate over each disease ID and insert a new record into the DiseaseRec table
        //            foreach (var perhaiz in perhaizids)
        //            {
        //                var perhaizN = new perhaizNuskha
        //                {
        //                    perhaiz_id = perhaizId,
        //                    nuskha_id = NuskhaId
        //                };

        //                db.DiseaseRecs.Add(diseaseRec);
        //            }

        //            db.SaveChanges();
        //        }

        //        return Request.CreateResponse(HttpStatusCode.OK, "Diseases saved successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}











        //[HttpGet]

        //public HttpResponseMessage showPerhaizNuskha(string perhaizfood, int d)
        //{
        //    try
        //    {
        //        var result =(from n i)





        //        return Request.CreateResponse(HttpStatusCode.OK, result);
        //        /*where par.Perhaiz1  == perhaizfood join n in db.Nuskhas on pn.*/

        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}

        //[HttpPost]

        //public HttpResponseMessage AddRemedy(int perhaizIds,int)
        //{
        //    try
        //    {




        //        var request = System.Web.HttpContext.Current.Request;
        //        if (request == null)
        //        {
        //            return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
        //        }

        //        List<Object> newNuskha = new List<object>();

        //        foreach (string i in arr)
        //        {
        //            int Id = Convert.ToInt32(i);
        //            string requestedname = request["name"];

        //            var requestedh_id = request["h_id"];
        //            var requestedpublicity = request["publicity"];

        //            var requestPerhaiz = request[arr{
        //                Id];

        //            }
        //        }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}


        [HttpPost]
        public HttpResponseMessage AddProduct()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                string requestedname = request["name"];
                string requestedNushkaid = request["N_id"];
                var requestgender = request["gender"];
                var requestprice = request["price"];

                var requestH_id = request["h_id"];
                var imageFile = request.Files["image"];
                if (imageFile == null || imageFile.ContentLength == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Image file is missing or empty");
                }



                var path = HttpContext.Current.Server.MapPath("~/Content/images/" + imageFile.FileName);
                imageFile.SaveAs(path);
                /*var acc = db.images.Where(s => s.nic == nic).FirstOrDefault();
                acc.profimage = fname;*/

                //// Save image file
                //string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                //string imagePath = HttpContext.Current.Server.MapPath("~/Content/Images/" + uniqueFileName);
                //imageFile.SaveAs(imagePath);
                Product newproduct = new Product();

                {

                    newproduct.nuskha_id = int.Parse(requestedNushkaid);
                    newproduct.name = requestedname;
                    newproduct.price = int.Parse(requestprice);

                    newproduct.gender = requestgender;
                    newproduct.hakeem_id = int.Parse(requestH_id);
                    //newproduct.image = imageFile.FileName;

                }
                db.Products.Add(newproduct);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, newproduct.id);


            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public HttpResponseMessage AddNushkaData()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                string requestedN_id = request["n_id"];
                var requestedd_id = request["d_id"];





                //var image_file = request.Files["image"];
                NuskhaDisease newnushka = new NuskhaDisease();
                {

                    //if (image_file == null)
                    //{
                    //    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image_file.FileName);
                    //    string imagePath = System.Web.HttpContext.Current.Server.MapPath("~/Content/Images/" + uniqueFileName);


                    //    image_file.SaveAs(imagePath);
                    //    newnushka.image = uniqueFileName;
                    //}

                    newnushka.disease_id = int.Parse(requestedd_id);
                    newnushka.nuskha_id = int.Parse(requestedN_id);



                };
                db.NuskhaDiseases.Add(newnushka);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, newnushka.id);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }


        }

        [HttpPost]
        public HttpResponseMessage AddIngrdeients()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }
                string requestname = request["name"];
                string requestpublicity = request["publicity"];

                Ingredient ing = new Ingredient();
                {
                    ing.name = requestname;
                    ing.Publicity = requestpublicity;
                }
                db.Ingredients.Add(ing);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, ing.id);


            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }

        }

        //Changes for Task

        [HttpPost]
        public HttpResponseMessage DiseaseRecord()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }
                string requestDisease = request["Disease"];
                string requestuserid = request["userid"];

                DiseaseRec record = new DiseaseRec();
                {
                    record.diseaseid = int.Parse(requestDisease);
                    record.userid = int.Parse(requestuserid);
                }
                db.DiseaseRecs.Add(record);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, record.id);


            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }



        }

        //[HttpPost]

        //public HttpResponseMessage rateIngredient(int userid, int ingid, int rating)
        //{
        //    try
        //    {
        //        var request = System.Web.HttpContext.Current.Request;

        //        if (request == null)
        //        {
        //            return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");

        //        }

        //        IngredientRating ingrate = new IngredientRating();
        //        {
        //            ingrate.ingredientid = ingid;
        //            ingrate.userid = userid;
        //            ingrate.Rating = rating;
        //        }
        //        db.IngredientRatings.Add(ingrate);
        //        db.SaveChanges();
        //        return Request.CreateResponse(HttpStatusCode.OK, "Ingredient Rating Added");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

        //    }
        //}



        //[HttpGet]
        //public HttpResponseMessage getIngredietnRat(int Nuskhaid)
        //{
        //    try
        //    {
        //        var request = System.Web.HttpContext.Current.Request;
        //        if (request == null)
        //        {
        //            return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
        //        }

        //        var check = (from n in db.Nuskhas
        //                     join s in db.NuskhaIngredients on n.id equals s.nuskha_id
        //                     join i in db.Ingredients on s.ingredient_id equals i.id
        //                     join u in db.IngredientRatings on i.id equals u.ingredientid
        //                     where n.id == Nuskhaid && u.Rating >= 3
        //                     select new
        //                     {
        //                         nuskhaingreid = s.ingredient_id,
        //                         NuskhaName = n.name,
        //                         ingredient = i.name,
        //                         ingredientquantity = s.quanity,
        //                         ingredientunit = s.unit,
        //                         ingredientrate = u.Rating,
        //                         AverageRating = db.IngredientRatings
        //                     }).OrderByDescending(x => x.AverageRating).ToList();
        //        if (check == null || !check.Any())
        //        {
        //            return Request.CreateResponse(HttpStatusCode.NotFound, "No datta found for the Provided Nuskhaid");
        //        }
        //        return Request.CreateResponse(HttpStatusCode.OK, check);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}

        [HttpGet]
        public HttpResponseMessage getRecordDisease(int userid)
        {
            try
            {
                var query = from i in db.DiseaseRecs
                            where i.userid == userid
                            select new
                            {
                                i.diseaseid
                            };
                var result = query.ToList();
                return Request.CreateResponse(HttpStatusCode.OK, result);
                if (query == null || !query.Any())
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No data found for the provided Nuskaid");
                }
            }

            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public HttpResponseMessage PostDisease()
        {
            try
            {
                // Get the disease details from the request body
                var name = HttpContext.Current.Request.Form["name"];
                //var description = HttpContext.Current.Request.Form["description"];

                // Check if the disease already exists in the database
                var existingDisease = db.Diseases.FirstOrDefault(d => d.name.ToLower() == name.ToLower());

                if (existingDisease != null)
                {
                    // Disease with the same name already exists, return conflict response
                    return Request.CreateResponse(HttpStatusCode.Conflict, "Disease already exists in the database.");
                }

                // Create a new Disease object
                var disease = new Disease
                {
                    name = name,
                    decription = null
                };

                // Add the disease to the database
                db.Diseases.Add(disease);
                db.SaveChanges();

                // Return success response
                return Request.CreateResponse(HttpStatusCode.Created, disease);
            }
            catch (Exception ex)
            {
                // Return error response
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }




        //[HttpPost]

        //public HttpResponseMessage ratingcomments()
        //{
        //    try
        //    {
        //        var request = System.Web.HttpContext.Current.Request;
        //        if (request == null)
        //        {
        //            return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
        //        }
        //        string requestn_id = request["n_id"];
        //        string requestu_id = request["u_id"];
        //        string requestrating = request["rating"];
        //        string requestcomments = request["comments"];

        //        Rate ing = new Rate();
        //        {
        //            ing.nuskha_id = int.Parse(requestn_id);
        //            ing.user_id = int.Parse(requestu_id);
        //            ing.rating = int.Parse(requestrating);
        //            ing.comment = requestcomments;
        //        }
        //        db.Rates.Add(ing);
        //        db.SaveChanges();
        //        return Request.CreateResponse(HttpStatusCode.OK, ing.id);


        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }

        //}



        [HttpPost]
        public HttpResponseMessage ratingcomments()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                string requestn_id = request["n_id"];
                string requestu_id = request["u_id"];
                string requestrating = request["rating"];
                string requestcomments = request["comments"];

                if (string.IsNullOrEmpty(requestn_id) || string.IsNullOrEmpty(requestu_id))
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "n_id and u_id are required");
                }

                int nuskha_id = int.Parse(requestn_id);
                int user_id = int.Parse(requestu_id);

                Rate ing = new Rate
                {
                    nuskha_id = nuskha_id,
                    user_id = user_id
                };

                bool hasData = false;

                if (!string.IsNullOrEmpty(requestrating))
                {
                    ing.rating = int.Parse(requestrating);
                    hasData = true;
                }

                if (!string.IsNullOrEmpty(requestcomments))
                {
                    ing.comment = requestcomments;
                    hasData = true;
                }

                if (!hasData)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Either rating or comments must be provided");
                }

                db.Rates.Add(ing);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, ing.id);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        //sir zahid wala kam    
        [HttpGet]
        public HttpResponseMessage SearchNushka(string diseaseIds)
        {
            try
            {
                string[] arr = diseaseIds.Split(',');

                var request = System.Web.HttpContext.Current.Request;

                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                List<object> result = new List<object>();
                foreach (string i in arr)
                {
                    int id = Convert.ToInt32(i);

                    var hello = (
                        from n in db.Nuskhas
                        join nd in db.NuskhaDiseases on n.id equals nd.nuskha_id
                        join nu in db.Users on n.hakeem_id equals nu.id
                        join d in db.Diseases on nd.disease_id equals d.id
                        where nd.disease_id == id && n.publicity == "public"
                        select new
                        {
                            Nuskhaid = n.id,
                            NuskhaName = n.name,
                            DiseaseName = d.name,
                            HakeemName = nu.name,
                            Hakeemid = nu.id,
                            perhaizid = n.perhaiz_id,
                            diseaseIds = nd.disease_id,
                            AverageRating = db.Rates
                                                .Where(r => r.nuskha_id == n.id)
                                                .Average(r => r.rating),
                            TotalUsersRated = db.Rates
                                                .Where(r => r.nuskha_id == n.id)
                                                .Select(r => r.user_id)
                                                .Distinct()
                                                .Count()
                        }
                    ).OrderByDescending(x => x.AverageRating).ToList(); // Order by AverageRating in descending order

                    result.AddRange(hello);
                }

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        public HttpResponseMessage GetAvgNuskhaRatingForOnlyhasRating(int userId)
        {
            using (HakeemhikmatAppEntities4 db = new HakeemhikmatAppEntities4())
            {
                var NuskhaAverageRating = (from u in db.Users
                                           join dis in db.DiseaseRecs on u.id equals dis.userid // Match user and their diseases
                                           join nd in db.NuskhaDiseases on dis.diseaseid equals nd.disease_id // Get Nuskhas for the user's diseases
                                           join ni in db.NuskhaIngredients on nd.nuskha_id equals ni.nuskha_id // Join with NuskhaIngredients to get ingredients
                                           join ir in db.Ingredient_Rating on ni.nuskha_id equals ir.nuskha_id // Join Ingredient_Rating to get ratings for the Nuskha
                                           join n in db.Nuskhas on nd.nuskha_id equals n.id // Join to get Nuskha details
                                           where u.id == userId // Filter by userId
                                           group ir by new { nd.nuskha_id, n.name } into g // Group by Nuskha ID and Name
                                           select new
                                           {
                                               NuskhaId = g.Key.nuskha_id,
                                               NuskhaName = g.Key.name,
                                               AverageRating = g.Average(x => x.Rating) // Calculate average rating for the Nuskha
                                           })
                                           .OrderBy(x => x.AverageRating) // Sort by average rating ascending
                                           .ToList();

                if (NuskhaAverageRating.Any())
                {
                    return Request.CreateResponse(HttpStatusCode.OK, NuskhaAverageRating);
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No data found for the user.");
                }
            }
        }




        [HttpGet]
        public HttpResponseMessage GetNuskhaRatingsByUserWithallNuskha(int userId)
        {
            using (HakeemhikmatAppEntities4 db = new HakeemhikmatAppEntities4())
            {
                // Get all Nuskhas associated with the user, along with their average ratings if available
                var nuskhaRatings = (from u in db.Users
                                     join dis in db.DiseaseRecs on u.id equals dis.userid // Match user and their diseases
                                     join nd in db.NuskhaDiseases on dis.diseaseid equals nd.disease_id // Get Nuskhas for the user's diseases
                                     join n in db.Nuskhas on nd.nuskha_id equals n.id // Join to get Nuskha details
                                     join ni in db.NuskhaIngredients on nd.nuskha_id equals ni.nuskha_id into nuskhaIngredients // Left join to gather ingredients
                                     from ing in nuskhaIngredients.DefaultIfEmpty() // Ensures we get all Nuskhas, even if they have no ingredients
                                     join ir in db.Ingredient_Rating on ing.nuskha_id equals ir.nuskha_id into ingredientRatings // Left join to gather ratings
                                     from rating in ingredientRatings.DefaultIfEmpty() // Ensures we get all Nuskhas, even if they have no ratings
                                     where u.id == userId // Filter by userId
                                     group new { n, rating } by new { n.id, n.name } into g // Group by Nuskha ID and Name
                                     select new
                                     {
                                         NuskhaId = g.Key.id,
                                         NuskhaName = g.Key.name,
                                         AverageRating = g.Average(x => (x.rating != null ? x.rating.Rating : (double?)null)), // Calculate average rating, handle nulls
                                         HasRating = g.Any(x => x.rating != null) // Check if there's at least one rating
                                     })
                                     .OrderByDescending(x => x.HasRating) // Sort by whether there's a rating first
                                     .ThenBy(x => x.AverageRating) // Then by average rating
                                     .ToList();

                if (nuskhaRatings.Any())
                {
                    return Request.CreateResponse(HttpStatusCode.OK, nuskhaRatings);
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No data found for the user.");
                }
            }
        }




        //[HttpGet]
        //public HttpResponseMessage SearchNushkaNew(string diseaseIds)
        //{
        //    try
        //    {
        //        // Split the input comma-separated string into an array of disease IDs
        //        string[] arr = diseaseIds.Split(',');

        //        var request = System.Web.HttpContext.Current.Request;

        //        if (request == null)
        //        {
        //            return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
        //        }

        //        List<object> result = new List<object>();

        //        foreach (string i in arr)
        //        {
        //            int diseaseId = Convert.ToInt32(i);

        //            // Query to get Nuskhas related to the given diseaseId
        //            var nushkas = (
        //                from n in db.Nuskhas
        //                join nd in db.NuskhaDiseases on n.id equals nd.nuskha_id
        //                join nu in db.Users on n.hakeem_id equals nu.id
        //                join d in db.Diseases on nd.disease_id equals d.id
        //                where nd.disease_id == diseaseId && n.publicity == "public"
        //                select new
        //                {
        //                    NuskhaId = n.id,
        //                    NuskhaName = n.name,
        //                    DiseaseName = d.name,
        //                    HakeemName = nu.name,
        //                    HakeemId = nu.id,
        //                    DiseaseId = nd.disease_id,
        //                    AverageNuskhaRating = db.Rates
        //                                           .Where(r => r.nuskha_id == n.id)
        //                                           .Average(r => r.rating),
        //                    TotalUsersRated = db.Rates
        //                                         .Where(r => r.nuskha_id == n.id)
        //                                         .Select(r => r.user_id)
        //                                         .Distinct()
        //                                         .Count(),
        //            // Ingredient details with average rating for each ingredient
        //            Ingredients = db.NuskhaIngredients
        //                                    .Where(ni => ni.nuskha_id == n.id)
        //                                    .Select(ni => new
        //                                    {
        //                                        IngredientId = ni.ingredient_id,
        //                                        IngredientName = db.Ingredients
        //                                                           .Where(ing => ing.id == ni.ingredient_id)
        //                                                           .Select(ing => ing.name)
        //                                                           .FirstOrDefault(),
        //                                        AverageRating = ni.Rating
        //                                    }).ToList()
        //                }
        //            ).ToList();

        //            // Order the Nuskhas by the average ingredient rating in ascending order
        //            var orderedNushkas = nushkas
        //                .OrderBy(x => x.Ingredients.Average(ing => ing.AverageRating))
        //                .ToList();

        //            result.AddRange(orderedNushkas);
        //        }

        //        return Request.CreateResponse(HttpStatusCode.OK, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}


        [HttpGet]
        public HttpResponseMessage GetSteps(int Nuskaid)
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;

                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                // Assuming 'db' is your Entity Framework DbContext instance
                var chk = (from n in db.Nuskhas
                           join s in db.NuskhaSteps on n.id equals s.nuskha_id

                           where n.id == Nuskaid
                           select new
                           {
                               Nuskhasteps = s.steps,
                               Nuskhaname = n.name,

                           }).ToList();

                if (chk == null || !chk.Any())
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No data found for the provided Nuskaid");
                }

                // If data is found, return the response with the data
                return Request.CreateResponse(HttpStatusCode.OK, chk);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        public HttpResponseMessage Getusage(int Nuskaid)
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;

                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                // Assuming 'db' is your Entity Framework DbContext instance
                var chk = (from n in db.Nuskhas

                           join u in db.Usages on n.id equals u.nushkha_id
                           where n.id == Nuskaid
                           select new
                           {

                               Nuskhausage = u.usages
                           }).ToList();

                if (chk == null || !chk.Any())
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No data found for the provided Nuskaid");
                }

                // If data is found, return the response with the data
                return Request.CreateResponse(HttpStatusCode.OK, chk);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        //[HttpGet]
        //public HttpResponseMessage GetIngredients(int Nuskaid)
        //{
        //    try
        //    {
        //        var request = System.Web.HttpContext.Current.Request;

        //        if (request == null)
        //        {
        //            return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
        //        }


        //        var chk = (from n in db.Nuskhas
        //                   join s in db.NuskhaIngredients on n.id equals s.nuskha_id
        //                   join i in db.Ingredients on s.ingredient_id equals i.id

        //                   where n.id == Nuskaid
        //                   select new
        //                   {
        //                       nuskhaid = s.nuskha_id,
        //                       ingredienid = s.ingredient_id,
        //                       Nuskhaname = n.name,
        //                       IngredientName = i.name,
        //                       ingredientquantity = s.quanity,
        //                       ingredientunit = s.unit,
        //                       rating = s.Rating
        //                   }).ToList();


        //        if (chk == null || !chk.Any())
        //        {
        //            return Request.CreateResponse(HttpStatusCode.NotFound, "No data found for the provided Nuskaid");
        //        }


        //        return Request.CreateResponse(HttpStatusCode.OK, chk);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}
        [HttpGet]
        public HttpResponseMessage GetCommentOfNuskha(int nid)
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;

                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                var comments = (from n in db.Rates
                                where n.nuskha_id == nid
                                select new
                                {
                                    nuskhaid = n.nuskha_id,
                                    rate = n.rating,
                                    Comment = n.comment,
                                    user = n.user_id,
                                })
                                .Where(c => c.Comment != null)
                                .ToList();

                // Instead of returning NotFound, return an empty list with 200 OK
                return Request.CreateResponse(HttpStatusCode.OK, comments);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }



        [HttpGet]

        public HttpResponseMessage Getproduct(int Nuskaid)
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;

                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }


                var chk = (from n in db.Nuskhas
                           join s in db.Products on n.id equals s.nuskha_id

                           where n.id == Nuskaid
                           select new
                           {
                               productid = s.id,
                               Nuskhaname = n.name,
                               Productname = s.name,
                               productprice = s.price,
                               productimage = s.image,
                           }).ToList();


                if (chk == null || !chk.Any())
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No data found for the provided Nuskaid");
                }


                return Request.CreateResponse(HttpStatusCode.OK, chk);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }



        [HttpPost]

        public HttpResponseMessage AddIngrdeintsquantity()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }
                string requestquantity = request["quantity"];

                string requestunit = request["unit"];
                string requestr_id = request["r_id"];
                string requesti_id = request["i_id"];


                NuskhaIngredient quantity = new NuskhaIngredient();
                {
                    quantity.nuskha_id = int.Parse(requestr_id);
                    quantity.ingredient_id = int.Parse(requesti_id);
                    quantity.quanity = int.Parse(requestquantity);
                    quantity.unit = requestunit;

                }
                db.NuskhaIngredients.Add(quantity);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, "added");

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public HttpResponseMessage AddSteps()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }
                string requeststeps = request["steps"];



                string requestr_id = request["r_id"];
                NuskhaStep steps = new NuskhaStep();
                {
                    steps.nuskha_id = int.Parse(requestr_id);
                    steps.steps = requeststeps;




                }
                db.NuskhaSteps.Add(steps);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, "Steps added");

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }



        [HttpPost]
        public HttpResponseMessage AddUsage()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                string requestusage = request["usage"];


                string requestr_id = request["r_id"];
                Usage addusage = new Usage();
                {
                    addusage.nushkha_id = int.Parse(requestr_id);

                    addusage.usages = requestusage;



                }
                db.Usages.Add(addusage);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, "added");

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public HttpResponseMessage Productrating()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }
                string requestp_id = request["p_id"];
                string requestu_id = request["u_id"];
                string requestrating = request["rating"];


                Productrating ing = new Productrating();
                {
                    ing.productid = int.Parse(requestp_id);
                    ing.userid = int.Parse(requestu_id);
                    ing.rating = int.Parse(requestrating);

                }
                db.Productratings.Add(ing);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, ing.id);


            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }

        }




        [HttpGet]
        public IHttpActionResult showAllDisease()
        {
            try
            {
                var chk = db.Diseases.Select(u => new
                {
                    u.id,
                    u.name
                });

                if (chk == null || !chk.Any())
                {
                    return Ok("NO DATA");

                }
                return Ok(chk);


            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


        [HttpGet]

        public IHttpActionResult showPerhiaz()
        {
            try
            {
                var showPerhaiz = db.Perhaizs.Select(u => new
                {
                    u.Id,
                    u.Perhaiz1
                });
                if (showPerhaiz == null || !showPerhaiz.Any())
                {
                    return Ok("No data coming  ");

                }
                return Ok(showPerhaiz);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        public IHttpActionResult GetAllRemedyAgainstHakeem(int id)
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;

                if (request == null)
                {
                    return BadRequest("Request is null");
                }

                // Check if the user with the given ID is a Hakeem
                var hakeem = db.Users.FirstOrDefault(u => u.id == id && u.rol == "Hakeem");
                if (hakeem == null)
                {
                    return BadRequest("Invalid Hakeem ID");
                }

                // Get the remedies (Nuskha) associated with the Hakeem
                var nuskhas = db.Nuskhas
                                .Where(n => n.hakeem_id == id)
                                .Select(n => new
                                {
                                    n.name,
                                    n.id,
                                    AverageRating = db.Rates
                                                      .Where(r => r.nuskha_id == n.id)
                                                      .Average(r => (double?)r.rating) ?? 0.0
                                }).ToList();

                if (nuskhas == null || !nuskhas.Any())
                {
                    return Ok("Hakeem has not uploaded any remedies yet");
                }

                return Ok(nuskhas);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        public HttpResponseMessage GetAverageRatingAgainstNuskhaId(int nuskhaId)
        {
            var averageRatingData = db.Rates
                .Where(r => r.nuskha_id == nuskhaId)
                .GroupBy(r => r.nuskha_id)
                .Select(g => new
                {

                    NuskhaId = g.Key,
                    AverageRating = g.Average(r => r.rating)
                })
                .FirstOrDefault();

            if (averageRatingData == null)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Nuskha not found or no ratings available.");
            }

            return Request.CreateResponse(HttpStatusCode.OK, averageRatingData);
        }

        [HttpPut]
        public HttpResponseMessage UpdateIngredient(int id)
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                string requestName = request["name"];



                var ingredient = db.Ingredients.Find(id);
                if (ingredient == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Ingredient not found");
                }


                ingredient.name = requestName;



                db.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK, "Ingredient updated successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        public HttpResponseMessage UpdateIngredientquantity(int i_id, int n_id)
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }

                string requestquantity = request["name"];
                string requestunit = request["name"];



                var ingredient = db.NuskhaIngredients.Find(i_id, n_id);
                if (ingredient == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Ingredient not found");
                }


                ingredient.quanity = int.Parse(requestquantity);
                ingredient.unit = requestunit;


                db.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK, "Ingredient updated successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpPost]
        public HttpResponseMessage HakeemRating()

        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }
                string requestu_id = request["u_id"];
                string requestrating = request["rating"];
                string requesth_id = request["h_id"];

                Hakeemrate newrate = new Hakeemrate();
                {
                    newrate.hakeem_id = int.Parse(requesth_id);
                    newrate.rating = int.Parse(requestrating);
                    newrate.user_id = int.Parse(requestu_id);

                }
                db.Hakeemrates.Add(newrate);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, newrate.id);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        public HttpResponseMessage GetBestHakeemNuskhas()
        {
            try
            {
                var bestHakeem = (from n in db.Nuskhas
                                  join r in db.Rates on n.id equals r.nuskha_id
                                  group r by n.hakeem_id into hakeemGroup
                                  orderby hakeemGroup.Average(x => x.rating) descending
                                  select new
                                  {
                                      HakeemId = hakeemGroup.Key,
                                      AverageRating = hakeemGroup.Average(x => x.rating)
                                  }).FirstOrDefault();

                if (bestHakeem == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No Hakeems found");
                }

                var hakeemDetails = (from h in db.Hakeems
                                     where h.id == bestHakeem.HakeemId
                                     select new
                                     {
                                         h.id
                                     }).FirstOrDefault();

                var nuskhas = (from n in db.Nuskhas
                               where n.hakeem_id == bestHakeem.HakeemId
                               select new
                               {
                                   n.id,
                                   n.hakeem_id,
                                   n.name,
                                   n.publicity,
                                   Rates = from r in db.Rates
                                           where r.nuskha_id == n.id
                                           select new
                                           {
                                               r.id,
                                               r.nuskha_id,
                                               r.user_id,
                                               r.comment,
                                               r.rating
                                           }
                               }).ToList();

                if (nuskhas == null || nuskhas.Count == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No Nuskhas found for the best Hakeem");
                }

                var result = new
                {
                    Hakeem = hakeemDetails,
                    Nuskhas = nuskhas
                };

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        public HttpResponseMessage GetHighestRatedHakeem()
        {
            try
            {
                // Calculate average ratings for Nuskhas
                var nuskhasAverageRatings = db.Rates
                    .GroupBy(r => r.nuskha_id)
                    .Select(g => new
                    {
                        NuskhaId = g.Key,
                        AverageRating = g.Average(r => r.rating)
                    })
                    .ToList();

                // Update Hakeem_AverageRate table with calculated averages
                var hakeemRatings = new Dictionary<int, List<double>>();

                foreach (var nuskhaRating in nuskhasAverageRatings)
                {
                    var hakeemId = db.Nuskhas
                        .Where(n => n.id == nuskhaRating.NuskhaId)
                        .Select(n => n.hakeem_id)
                        .FirstOrDefault();

                    if (hakeemId.HasValue)
                    {
                        if (!hakeemRatings.ContainsKey(hakeemId.Value))
                        {
                            hakeemRatings[hakeemId.Value] = new List<double>();
                        }
                        hakeemRatings[hakeemId.Value].Add(nuskhaRating.AverageRating ?? 0); // Ensure non-null value
                    }
                }

                // Update Hakeem_AverageRate table
                foreach (var hakeemRating in hakeemRatings)
                {
                    var hakeemId = hakeemRating.Key;
                    var averageRating = hakeemRating.Value.Average();

                    var existingHakeemRate = db.Hakeem_AverageRate
                        .FirstOrDefault(h => h.hakeem_id == hakeemId);

                    if (existingHakeemRate != null)
                    {
                        existingHakeemRate.AverageRating = averageRating;
                    }
                    else
                    {
                        db.Hakeem_AverageRate.Add(new Hakeem_AverageRate
                        {
                            hakeem_id = hakeemId,
                            AverageRating = averageRating
                        });
                    }
                }

                db.SaveChanges();

                // Fetch highest-rated Hakeem
                var highestRatedHakeem = db.Hakeem_AverageRate
                    .OrderByDescending(hr => hr.AverageRating)
                    .FirstOrDefault();

                if (highestRatedHakeem == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No Hakeem found with ratings.");
                }

                // Fetch associated Nuskhas with their ratings for the highest-rated Hakeem
                var associatedNuskhas = db.Nuskhas
                    .Where(n => n.hakeem_id == highestRatedHakeem.hakeem_id)
                    .Select(n => new
                    {
                        NuskhaId = n.id,
                        NuskhaName = n.name,
                        Ratings = n.Rates.Select(r => new
                        {
                            RateId = r.id,
                            Rating = r.rating
                        })
                    })
                    .ToList();

                // Return the highest-rated Hakeem and their Nuskhas
                var response = new
                {
                    HakeemId = highestRatedHakeem.hakeem_id,
                    AverageRating = highestRatedHakeem.AverageRating,
                    AssociatedNuskhas = associatedNuskhas
                };

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }






        [HttpGet]
        public HttpResponseMessage Searchhakeem(string diseaseIds)
        {
            try
            {
                string[] arr = diseaseIds.Split(',');
                var request = System.Web.HttpContext.Current.Request;
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
                }
                List<object> result = new List<object>();
                foreach (string i in arr)
                {
                    int id = Convert.ToInt32(i);


                    var hakeemNuskhaRatings = (
                        from n in db.Nuskhas
                        join nd in db.NuskhaDiseases on n.id equals nd.nuskha_id
                        join nu in db.Users on n.hakeem_id equals nu.id
                        join d in db.Diseases on nd.disease_id equals d.id
                        where nd.disease_id == id && n.publicity == "public"
                        select new
                        {
                            Nuskhaid = n.id,
                            NuskhaId = n.id,
                            NuskhaName = n.name,
                            DiseaseName = d.name,
                            HakeemId = nu.id,
                            HakeemName = nu.name,
                            hakeemid = nu.id,
                            AverageRating = db.Hakeemrates
                                        .Where(r => r.id == n.hakeem_id)
                                        .Average(r => r.rating),
                            NuskhaRating = db.Rates
                                            .Where(r => r.nuskha_id == n.id)
                                            .Average(r => (double?)r.rating) ?? 0,
                            RatingCount = db.Rates
                                    .Where(r => r.nuskha_id == n.id)
                                    .Count()
                        }
                   ).OrderByDescending(x => x.AverageRating).ToList();


                    var hakeemAverageRatings = hakeemNuskhaRatings
                        .GroupBy(x => x.HakeemId)
                        .Select(g => new
                        {
                            HakeemId = g.Key,
                            AverageRating = g.Average(x => x.NuskhaRating),

                        })
                        .ToList();

                    var finalResult = (
                        from nuskha in hakeemNuskhaRatings
                        join hr in hakeemAverageRatings on nuskha.HakeemId equals hr.HakeemId
                        select new
                        {
                            Nuskhaid = nuskha.NuskhaId,
                            NuskhaName = nuskha.NuskhaName,
                            DiseaseName = nuskha.DiseaseName,
                            HakeemName = nuskha.HakeemName,
                            HakeemId = nuskha.HakeemId,
                            AverageRating = hr.AverageRating,
                            RatingCount = nuskha.RatingCount,
                        }
                    ).OrderByDescending(x => x.AverageRating).ToList();

                    result.AddRange(finalResult);
                }

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        public IHttpActionResult showAllDiseaseAgain()
        {
            try
            {
                var chk = db.Diseases.Select(u => new
                {
                    u.id,
                    u.name
                });

                if (chk == null || !chk.Any())
                {
                    return Ok("NO DATA");

                }
                return Ok(chk);


            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        //    [HttpPost]



        //    public HttpResponseMessage saveHistory(int userId, [FromBody] List<int> diseaseIds)
        //{
        //    try
        //    {
        //        // Fetch the user based on userId
        //        var user = db.Users.FirstOrDefault(u => u.id == userId);

        //        // Check if the user exists
        //        if (user == null)
        //        {
        //            return Request.CreateResponse(HttpStatusCode.NotFound, "User not found.");
        //        }

        //        // Check if the user's role is Patient
        //        if (user.rol != "Patient")
        //        {
        //            return Request.CreateResponse(HttpStatusCode.BadRequest, "The user is not a patient.");
        //        }

        //        // Fetch the disease names from the Disease table based on diseaseIds
        //        var diseases = db.Diseases
        //                         .Where(d => diseaseIds.Contains(d.id))
        //                         .Select(d => d.name)
        //                         .ToList();

        //        // Check if any diseases were found
        //        if (!diseases.Any())
        //        {
        //            return Request.CreateResponse(HttpStatusCode.BadRequest, "No valid diseases found for the provided IDs.");
        //        }

        //        // Update the Diseases column for the user
        //        user. = string.Join(",", diseases);

        //        // Save changes to the database
        //        db.SaveChanges();

        //        return Request.CreateResponse(HttpStatusCode.OK, "Diseases updated successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception (this can be expanded with proper logging mechanisms)
        //        // Return a generic error response
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while updating the diseases. " + ex.Message);
        //    }
        //}

        //Summer Project work

        [HttpPost]

        public HttpResponseMessage SaveDiseases(int userId)
        {
            // Read the request body as a JSON string
            var requestBody = Request.Content.ReadAsStringAsync().Result;

            // Deserialize the JSON string into a list of integers
            List<int> diseaseIds;
            try
            {
                diseaseIds = JsonConvert.DeserializeObject<List<int>>(requestBody);
            }
            catch (JsonException)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid JSON format");
            }

            // Validate input
            if (userId <= 0 || diseaseIds == null || !diseaseIds.Any())
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid input data");
            }

            try
            {
                using (var db = new HakeemhikmatAppEntities4())
                {
                    // Iterate over each disease ID and insert a new record into the DiseaseRec table
                    foreach (var diseaseId in diseaseIds)
                    {
                        var diseaseRec = new DiseaseRec
                        {
                            userid = userId,
                            diseaseid = diseaseId
                        };

                        db.DiseaseRecs.Add(diseaseRec);
                    }

                    db.SaveChanges();
                }

                return Request.CreateResponse(HttpStatusCode.OK, "Diseases saved successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        //[HttpPost]
        //public HttpResponseMessage RateNuskhaAndIngredients(int nuskhaId, int userId, int nuskhaRating, Dictionary<int, int> ingredientRatings)
        //{
        //    using (HakeemhikmatAppEntities1 db = new HakeemhikmatAppEntities1())
        //    {
        //        try
        //        {
        //            // Ensure the Nuskha rating is within the valid range (1 to 5)
        //            if (nuskhaRating < 1 || nuskhaRating > 5)
        //            {
        //                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Nuskha rating must be between 1 and 5.");
        //            }

        //            // Save the Nuskha rating by the user
        //            Rate nuskhaRate = new Rate
        //            {
        //                nuskha_id = nuskhaId,
        //                user_id = userId,
        //                rating = nuskhaRating
        //            };
        //            db.Rates.Add(nuskhaRate);

        //            // Start with the original Nuskha rating
        //            int adjustedRating = nuskhaRating;

        //            // Adjust the Nuskha rating only if ingredient ratings are provided
        //            if (ingredientRatings != null && ingredientRatings.Any())
        //            {
        //                foreach (var ingredientRating in ingredientRatings)
        //                {
        //                    int ingredientId = ingredientRating.Key;
        //                    int rating = ingredientRating.Value;

        //                    // Ensure the ingredient rating is within the valid range (1 to 5)
        //                    if (rating < 1 || rating > 5)
        //                    {
        //                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Ingredient rating must be between 1 and 5.");
        //                    }

        //                    // Find the NuskhaIngredient record
        //                    var nuskhaIngredient = db.NuskhaIngredients
        //                        .FirstOrDefault(ni => ni.nuskha_id == nuskhaId && ni.ingredient_id == ingredientId);

        //                    if (nuskhaIngredient != null)
        //                    {
        //                        // Update the rating of the ingredient
        //                        nuskhaIngredient.Rating = rating;

        //                        // Adjust the Nuskha rating negatively if the ingredient rating is below 5
        //                        if (rating < 5)
        //                        {
        //                            // The adjustment is proportional based on how far the rating is below 5
        //                            adjustedRating -= (5 - rating);
        //                        }
        //                    }
        //                }

        //                // Ensure the adjusted rating is within the valid range (1 to 5)
        //                adjustedRating = Math.Max(1, adjustedRating);  // Ensure it doesn't go below 1
        //                adjustedRating = Math.Min(5, adjustedRating);  // Ensure it doesn't exceed 5
        //            }

        //            // Save all changes to the database
        //            db.SaveChanges();

        //            // Return the adjusted Nuskha rating
        //            return Request.CreateResponse(HttpStatusCode.OK, new { AdjustedNuskhaRating = adjustedRating });
        //        }
        //        catch (Exception ex)
        //        {
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
        //        }
        //    }
        //}

        //[HttpGet]
        //public HttpResponseMessage GetIngredientsByNuskha(int nuskhaId)
        //{
        //    try
        //    {
        //        var ingredients = db.NuskhaIngredients
        //                            .Where(ni => ni.nuskha_id == nuskhaId)
        //                            .Select(ni => new
        //                            {
        //                                ni.id,
        //                                ni.ingredient_id,
        //                                IngredientName = db.Ingredients.FirstOrDefault(i => i.id == ni.ingredient_id).name,
        //                                ni.quanity,
        //                                ni.unit
        //                            }).ToList();

        //        if (ingredients == null || !ingredients.Any())
        //        {
        //            return Request.CreateResponse(HttpStatusCode.NotFound, "No ingredients found for the specified Nuskha.");
        //        }

        //        return Request.CreateResponse(HttpStatusCode.OK, ingredients);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}
        [HttpGet]

        public HttpResponseMessage getIngredietnts(int NuskhaId)
        {
            try
            {
                var Ing = db.NuskhaIngredients
                    .Where(ni => ni.nuskha_id == NuskhaId)
                    .Select(ni => new
                    {
                        ni.id,
                        ni.ingredient_id,
                        ingName = db.Ingredients.FirstOrDefault(i => i.id == ni.ingredient_id).name,
                        ni.quanity,
                        ni.unit
                    }).ToList();

                if (Ing == null & !Ing.Any())
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No Ingredients found against that Nuskha id ");
                };

                return Request.CreateResponse(HttpStatusCode.OK, Ing);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPost]
        public HttpResponseMessage UpdateNuskhaIngredient(int nuskhaId, int ingredientId, string ingredientName = null,
            int? quantity = null, string unit = null)
        {
            // Fetch NuskhaIngredient record to be updated
            var nuskhaIngredient = db.NuskhaIngredients
                .FirstOrDefault(ni => ni.nuskha_id == nuskhaId && ni.ingredient_id == ingredientId);

            if (nuskhaIngredient == null)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, "NuskhaIngredient record not found.");
            }

            // Fetch Ingredient record if ingredientName is provided
            if (!string.IsNullOrEmpty(ingredientName))
            {
                var ingredient = db.Ingredients.FirstOrDefault(i => i.id == ingredientId);
                if (ingredient == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Ingredient not found.");
                }

                ingredient.name = ingredientName;
                db.SaveChanges();
            }

            // Update the NuskhaIngredient record
            if (quantity.HasValue)
            {
                nuskhaIngredient.quanity = quantity.Value;
            }
            if (!string.IsNullOrEmpty(unit))
            {
                nuskhaIngredient.unit = unit;
            }

            db.SaveChanges();

            return Request.CreateResponse(HttpStatusCode.OK, "NuskhaIngredient updated successfully.");
        }

        //[HttpGet]
        //public HttpResponseMessage GetNuskhaIngredientRatings(int nuskhaId)
        //{
        //    try
        //    {
        //        using (var db = new HakeemhikmatAppEntities2())
        //        {
        //            // Fetch ingredient ratings for the given nuskhaId
        //            var ingredientRatings = (
        //                from ni in db.NuskhaIngredients
        //                where ni.nuskha_id == nuskhaId
        //                group ni by ni.ingredient_id into g
        //                let averageRating = g.Average(x => x.Rating)
        //                let ratingCount = g.Count()
        //                select new
        //                {
        //                    IngredientId = g.Key,
        //                    AverageRating = averageRating,
        //                    RatingCount = ratingCount
        //                }
        //            ).ToList();

        //            // Calculate the total number of unique users who rated the nuskha
        //            var totalUserRatings = db.NuskhaIngredients
        //                .Where(ni => ni.nuskha_id == nuskhaId)
        //                .Select(ni => ni.user_id)
        //                .Distinct()
        //                .Count();

        //            // Create the response object
        //            var response = new
        //            {
        //                IngredientRatings = ingredientRatings,
        //                TotalUserRatings = totalUserRatings
        //            };

        //            return Request.CreateResponse(HttpStatusCode.OK, response);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}
        //[HttpGet]
        //public HttpResponseMessage GetAverageIngredientRatings(int nuskhaId)
        //{
        //    try
        //    {
        //        // Query to fetch the average rating of each ingredient in the Nuskha along with quantity and unit
        //        var averageRatings = db.NuskhaIngredients
        //            .Where(ni => ni.nuskha_id == nuskhaId)  // Get ingredients for the given NuskhaId
        //            .Select(ni => new
        //            {
        //                IngredientId = ni.ingredient_id,  // Fetch ingredient ID
        //        IngredientName = db.Ingredients
        //                                  .Where(i => i.id == ni.ingredient_id)
        //                                  .Select(i => i.name)
        //                                  .FirstOrDefault(),  // Fetch ingredient name
        //        Quantity = ni.quanity,  // Fetch ingredient quantity
        //        Unit = ni.unit,  // Fetch ingredient unit (e.g., grams, ml, etc.)
        //        AverageRating = db.IngredientRatings
        //                                  .Where(ir => ir.nuskha_ingredient_id == ni.id)
        //                                  .Average(ir => (double?)ir.rating) ?? 0  // Calculate average rating or return 0 if no ratings
        //    })
        //            .ToList();

        //        // Return result as a JSON response
        //        return Request.CreateResponse(HttpStatusCode.OK, averageRatings);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle any errors and return a 500 Internal Server Error response
        //        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}
        [HttpPost]
        public HttpResponseMessage PostIngredientRating(int user_id, int nuskha_id, int ingredient_id, int rating)
        {
            using (HakeemhikmatAppEntities4 db = new HakeemhikmatAppEntities4())
            {
                try
                {
                    // Check if the user has already rated this ingredient in the specific Nuskha
                    var existingRating = db.Ingredient_Rating
                        .FirstOrDefault(r => r.user_id == user_id && r.nuskha_id == nuskha_id && r.ingredient_id == ingredient_id);

                    if (existingRating != null)
                    {
                        // If rating exists, update the rating
                        existingRating.Rating = rating;
                    }
                    else
                    {
                        // Create a new rating entry
                        Ingredient_Rating newRating = new Ingredient_Rating
                        {
                            user_id = user_id,
                            nuskha_id = nuskha_id,
                            ingredient_id = ingredient_id,
                            Rating = rating
                        };
                        db.Ingredient_Rating.Add(newRating);
                    }

                    // Save changes to the database
                    db.SaveChanges();
                    return Request.CreateResponse(HttpStatusCode.OK, "Rating submitted successfully.");
                }
                catch (Exception ex)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Error: " + ex.Message);
                }



            }


        }

        [HttpGet]
        public HttpResponseMessage GetAverageRatings(int nuskha_id)
        {
            using (HakeemhikmatAppEntities4 db = new HakeemhikmatAppEntities4())
            {
                try
                {
                    // Fetch all ingredients of the specified Nuskha along with their average ratings
                    var ingredientRatings = db.NuskhaIngredients
                        .Where(ni => ni.nuskha_id == nuskha_id)
                        .Select(ni => new
                        {
                            IngredientId = ni.ingredient_id,
                            IngredientName = ni.Ingredient.name,
                            AverageRating = db.Ingredient_Rating
                                             .Where(ir => ir.nuskha_id == nuskha_id && ir.ingredient_id == ni.ingredient_id)
                                             .Average(ir => (decimal?)ir.Rating) ?? 0 // Null-safe average calculation
                        }).ToList();

                    if (ingredientRatings.Count == 0)
                    {
                        return Request.CreateResponse(HttpStatusCode.NotFound, "No ingredients found for this Nuskha.");
                    }

                    return Request.CreateResponse(HttpStatusCode.OK, ingredientRatings);
                }
                catch (Exception ex)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Error: " + ex.Message);
                }
            }
        }

        [HttpGet]

        public HttpResponseMessage GetNuskhasAgainstNegativeIngredient(int userId)
        {
            // Validate userId
            if (userId <= 0)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid user ID.");
            }

            // Get all Nuskhas that the user has rated negatively
            var excludedNuskhas = (from ir in db.Ingredient_Rating
                                   where ir.user_id == userId && ir.Rating < 0
                                   select ir.ingredient_id) // Get ingredient IDs with negative ratings
                                    .ToList();

            // Get all Nuskhas associated with the excluded ingredient IDs
            var nuskhasToExclude = (from ni in db.NuskhaIngredients
                                    where excludedNuskhas.Contains(ni.ingredient_id)
                                    select ni.nuskha_id).Distinct().ToList();

            // Fetch all Nuskhas excluding those that have been rated negatively by the user
            var nuskhas = (from n in db.NuskhaIngredients
                           where !nuskhasToExclude.Contains(n.nuskha_id)
                           select new
                           {
                               NuskhaId = n.nuskha_id,
                               IngredientId = n.ingredient_id
                           })
                           .Distinct()
                           .ToList();

            // Check if any Nuskhas were found
            if (nuskhas.Count == 0)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, "No Nuskhas found.");
            }

            return Request.CreateResponse(HttpStatusCode.OK, nuskhas);
        }

        [HttpGet]
        public HttpResponseMessage GetIngredientsWithHighRating(int nuskhaId)
        {
            try
            {
                // Query to get ingredients with their average rating for a specific nuskha
                var ingredientsWithRatings = (from ing in db.Ingredients  // Access the Ingredients table
                                              join ingRating in db.Ingredient_Rating  // Access the Ingredient_Rating table
                                              on ing.id equals ingRating.ingredient_id  // Join based on ingredient_id
                                              where ingRating.nuskha_id == nuskhaId  // Filter for specific nuskha_id
                                              group ingRating by new { ing.id, ing.name } into g  // Group by ingredient id and name
                                              select new
                                              {
                                                  IngredientId = g.Key.id,
                                                  IngredientName = g.Key.name,
                                                  AverageRating = g.Average(x => x.Rating)  // Calculate average rating
                                              })
                                              .Where(x => x.AverageRating > 3)  // Filter to get only ingredients with average rating > 3
                                              .ToList();

                // Check if any ingredients are found
                if (ingredientsWithRatings.Count == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No ingredients found with average rating greater than 3.");
                }

                // Return the list of ingredients with their average ratings
                return Request.CreateResponse(HttpStatusCode.OK, ingredientsWithRatings);
            }
            catch (Exception ex)
            {
                // In case of any error, return a 500 status with the exception message
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        //public class NuskhaController : ApiController
        //    {
        //        // Use the provided entity framework context to access the database
        //        HakeemhikmatAppEntities2 db = new HakeemhikmatAppEntities2();

        //        // API to get ingredients with average rating greater than or equal to 3 for a specific nuskha
        //        [HttpGet]
        //        [Route("api/GetIngredientsWithHighRating")]
        //        public HttpResponseMessage GetIngredientsWithHighRating(int nuskhaId)
        //        {
        //            try
        //            {
        //                // Query to get ingredients with their average rating for a specific nuskha
        //                var ingredientsWithRatings = (from ing in db.Ingredients  // Access the Ingredients table
        //                                              join ingRating in db.Ingredient_Rating  // Access the Ingredient_Rating table
        //                                              on ing.id equals ingRating.ingredient_id  // Join based on ingredient_id
        //                                              where ingRating.nuskha_id == nuskhaId  // Filter for specific nuskha_id
        //                                              group ingRating by new { ing.id, ing.name } into g  // Group by ingredient id and name
        //                                              select new
        //                                              {
        //                                                  IngredientId = g.Key.id,
        //                                                  IngredientName = g.Key.name,
        //                                                  AverageRating = g.Average(x => x.Rating)  // Calculate average rating
        //                                              })
        //                                              .Where(x => x.AverageRating >= 3)  // Filter to get only ingredients with average rating >= 3
        //                                              .ToList();

        //                // Check if any ingredients are found
        //                if (ingredientsWithRatings.Count == 0)
        //                {
        //                    return Request.CreateResponse(HttpStatusCode.NotFound, "No ingredients found with average rating greater than or equal to 3.");
        //                }

        //                // Return the list of ingredients with their average ratings
        //                return Request.CreateResponse(HttpStatusCode.OK, ingredientsWithRatings);
        //            }
        //            catch (Exception ex)
        //            {
        //                // In case of any error, return a 500 status with the exception message
        //                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
        //            }
        //        }
        //    }

        [HttpGet]
        public HttpResponseMessage SearchNuskhaWithoutPerhaiz(string perhaizName)
        {
            try
            {
                // Step 1: Find the perhaiz_id for the given perhaiz name
                var perhaiz = db.Perhaizs.FirstOrDefault(p => p.Perhaiz1 == perhaizName);

                if (perhaiz == null)
                {
                    // If no perhaiz found, return all nuskha names since no nuskhas need to be excluded
                    var allNuskhaNames = db.Nuskhas.Select(n => n.name).ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, allNuskhaNames);
                }

                // Step 2: Find all nuskha_ids linked to the found perhaiz_id
                var nuskhaIdsWithPerhaiz = db.perhaizNuskhas
                    .Where(pn => pn.perhaiz_id.ToString() == perhaiz.Id)
                    .Select(pn => pn.nuskha_id)
                    .ToList();

                // Step 3: Get all nuskha names that do not contain the searched perhaiz
                var nuskhasWithoutPerhaiz = db.Nuskhas
                    .Where(n => !nuskhaIdsWithPerhaiz.Contains(n.id))
                    .Select(n => n.name) // Select only the names
                    .ToList();

                // Step 4: If no nuskhas are found without the specified perhaiz, return a 404
                if (nuskhasWithoutPerhaiz.Count == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No nuskhas available without the specified perhaiz.");
                }

                // Step 5: Return the list of nuskha names without the specified perhaiz
                return Request.CreateResponse(HttpStatusCode.OK, nuskhasWithoutPerhaiz);
            }
            catch (Exception ex)
            {
                // Handle any unexpected errors and return a 500 error
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


    }

    // API to search Nuskha by excluding specific perhaiz items

}



