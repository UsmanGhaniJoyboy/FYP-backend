//using Hakeemhikmat.Models;
//using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.Data.Entity;
//using System.Linq;
//using System.Net;
//using System.Net.Http;
//using System.Text.RegularExpressions;
//using System.Web.Http;

//public class SearchController : ApiController
//{
//    HakeemhikmatAppEntities3 db = new HakeemhikmatAppEntities3();

//    //[HttpGet]
//    //public HttpResponseMessage SearchNushka(int diseaseId, int maxAge, string gender)
//    //{
//    //    try
//    //    {
//    //        var request = System.Web.HttpContext.Current.Request;

//    //        if (request == null)
//    //        {
//    //            return Request.CreateResponse(HttpStatusCode.BadRequest, "Request is null");
//    //        }

//    //        var result = from nuskha in db.Nuskhas
//    //                     join nushkaDisease in db.NuskhaDiseases
//    //                         on nuskha.id equals nushkaDisease.nuskha_id
//    //                     join disease in db.Diseases
//    //                         on nushkaDisease.disease_id equals disease.id
//    //                     where nushkaDisease.disease_id == diseaseId &&
//    //                           nushkaDisease.maxage == maxAge &&
//    //                           nushkaDisease.gender == gender
//    //                     select new
//    //                     {
//    //                         Nuskha = nuskha,
//    //                         NushkaDisease = nushkaDisease,
//    //                         Disease = disease
//    //                     };

//    //        if (result == null || !result.Any())
//    //        {
//    //            return Request.CreateResponse(HttpStatusCode.NotFound, "No matching records found");
//    //        }

//    //        return Request.CreateResponse(HttpStatusCode.OK, result);
//    //    }
//    //    catch (Exception ex)
//    //    {
//    //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
//    //    }
//    //}

//    [HttpGet]
//    public HttpResponseMessage Searchbydisease(string disease)
//    {
//        try
//        {
//            var query = from user in db.Users
//                        join Hakeem in db.Hakeems on user.id equals Hakeem.id
//                        into hakeemGroup
//                        from hakeem in hakeemGroup.DefaultIfEmpty()
//                        join Disease in db.Diseases on hakeem.id equals
//                        into diseaseGroup
//                        from Disease in diseaseGroup.DefaultIfEmpty()
//                        where Disease.name == disease
//                        select new
//                        {
//                            User = new
//                            {
//                                user.email,
//                                user.name,
//                                user.password,
//                                user.image
//                            },
//                            Hakeem = new
//                            {
//                                HakeemId = hakeem != null ? hakeem.hakeem_id : (int?)null,

//                            },
//                            Disease = new
//                            {
//                                DiseaseId = disease != null ? Disease.id : (int?)null,
//                                Disease.hakeem_id,
//                                Disease.name,
//                                Disease.decription

//                            }
//                        };


//            return Request.CreateResponse(System.Net.HttpStatusCode.OK, query.ToList<object>());
//        }
//        catch (Exception ex)
//        {
//            return Request.CreateResponse(System.Net.HttpStatusCode.InternalServerError, ex.Message);
//        }
//    }

//    public HttpResponseMessage Searchbyhakeembyproduct(String name)
//    {
//        try
//        {
//            var query = from user in db.Users
//                        join Hakeem in db.Hakeems on user.id equals Hakeem.id
//                        into hakeemGroup
//                        from hakeem in hakeemGroup.DefaultIfEmpty()
//                        join Product in db.Products on hakeem.id equals Product.hakeem_id
//                        into productGroup
//                        from Product in productGroup.DefaultIfEmpty()
//                        where Product.name == name 
//                        select new
//                        {
//                            User = new
//                            {
//                                user.email,
//                                user.name,
//                                user.password,
                             
//                                user.rol
//                            },
//                            //Hakeem = new
//                            //{
//                            //    HakeemId = hakeem != null ? hakeem.id : (int?)null,
                             
//                            //},
//                            Product = new
//                            {
//                                Productid = name != null ? Product.id : (int?)null,
//                                Product.name,
//                                Product.price,
                                
                          
                              
                               
                                
//                            }
//                        };


//            return Request.CreateResponse(System.Net.HttpStatusCode.OK, query.ToList<object>());
//        }
//        catch (Exception ex)
//        {
//            return Request.CreateResponse(System.Net.HttpStatusCode.InternalServerError, ex.Message);
//        }
//    }
//    [HttpGet]
//    public HttpResponseMessage SearchbyNuskha(string Name)
//    {
//        db.Configuration.ProxyCreationEnabled = false;
//        db.Configuration.LazyLoadingEnabled = false;
//        try
//        {
//            var query = from user in db.Users
//                        join Hakeem in db.Hakeems on user.id equals Hakeem.id
//                        into hakeemGroup
//                        from hakeem in hakeemGroup.DefaultIfEmpty()
//                        join Nuskha in db.Nuskhas on hakeem.id equals Nuskha.hakeem_id
//                        into Nuskhagroup
//                        from Nuskha in Nuskhagroup.DefaultIfEmpty()
//                        where  Nuskha.name== Name 
//                        select new
//                        {

//                         /*   Hakeem = new
//                            {
//                                //   HakeemId = hakeem != null ? hakeem.hakeem_id : (int?)null,

//                            },*/
//                            User = new
//                            {
//                                user.name,
//                                user.email,
                                
//                                user.rol
//                            },
//                            Nushka = new
//                            {
//                              //  Nushkaid = Name != null ? Nuskha.id : (int?)null,
//                                Nuskha.name,
//                          //
                               
                               
                              
//                            }
//                        };




//            return Request.CreateResponse(System.Net.HttpStatusCode.OK, query.ToList<object>());
//        }
//        catch (Exception ex)
//        {
//            return Request.CreateResponse(System.Net.HttpStatusCode.InternalServerError, ex.Message);
//        }
//    }
//}

