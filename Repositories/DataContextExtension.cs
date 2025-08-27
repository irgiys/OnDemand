////using HMMI.Models;
////using HMMI.Helpers;
//using System.Linq.Expressions;
//using Microsoft.EntityFrameworkCore.Metadata;
//using OnDemandTest.Repositories;

//namespace OnDemandTest.Repositories
//{
//    public static class DataContextExtensions
//    {

//        public static void Create<TModel>(this DataContext db, TModel model, string CreatedBy)
//            where TModel : class, IModel, new()
//        {
//            model.Id = Guid.NewGuid();
//            model.IsDeleted = false;
//            model.DateCreated = DateTime.Now;
//            model.CreatedBy = CreatedBy;
//            db.Set<TModel>().Add(model);
//        }

//        public static void Update<TModel>(this DataContext db, TModel model, string modifiedById)
//            where TModel : class, IModel, new()
//        {
//            if (modifiedById != null)
//            {
//                model.DateUpdated = DateTime.Now;
//                model.UpdatedBy = modifiedById;
//            }
//        }

//        public static void Delete<TModel>(this DataContext db, Guid? id, string deletedById)
//            where TModel : class, IModel, new()
//        {
//            var model = db.Set<TModel>().Find(id);
//            model.IsDeleted = true;
//            model.DateUpdated = DateTime.Now;
//            model.UpdatedBy = deletedById;
//        }

//        public static void Delete<TModel>(this DataContext db, Expression<Func<TModel, bool>> criteria, string deletedById)
//            where TModel : class, IModel, new()
//        {
//            var listId = db.Set<TModel>().Where(criteria).Select(x => x.Id);
//            foreach (var id in listId)
//            {
//                var model = db.Set<TModel>().Find(id);
//                model.IsDeleted = true;
//                model.DateUpdated = DateTime.Now;
//                model.UpdatedBy = deletedById;
//            }
//        }

//        public static void Remove<TModel>(this DataContext db, Guid? id)
//            where TModel : class, IModel, new()
//        {
//            var model = db.Set<TModel>().Find(id);
//            db.Set<TModel>().Remove(model);
//        }

//        public static void Remove<TModel>(this DataContext db, Expression<Func<TModel, bool>> criteria)
//            where TModel : class, IModel, new()
//        {
//            var listId = db.Set<TModel>().Where(criteria).Select(x => x.Id);
//            foreach (var id in listId)
//            {
//                var model = db.Set<TModel>().Find(id);
//                db.Set<TModel>().Remove(model);
//            }
//        }

//        public static TResult Get<TModel, TResult>(this DataContext db, Guid? id)
//            where TModel : class, IModel, new()
//        {
//            return db.Set<TModel>()
//                    .Where(x => x.Id == id)
//                    .Project().To<TResult>()
//                    .FirstOrDefault();
//        }

//        public static List<TResult> GetList<TModel, TResult>(this DataContext db) where TModel : class, IModel, new()
//        {
//            return db.Set<TModel>()
//                    .Where(x => x.IsDeleted == false)
//                    .Project().To<TResult>()
//                    .ToList();
//        }

//        public static IQueryable<TModel> GetQuery<TModel>(this DataContext db) where TModel : class, IModel, new()
//        {
//            return db.Set<TModel>().Where(x => x.IsDeleted == false);
//        }

//        public static StampInfo GetStampInfo<TModel>(this DataContext db, Guid? id)
//            where TModel : class, IModel, new()
//        {
//            var model = db.Set<TModel>().Find(id);

//            if (model == null) return null;

//            var stampInfo = new StampInfo();
//            stampInfo.CreatedBy = model.CreatedBy;
//            stampInfo.UpdatedBy = model.UpdatedBy;
//            stampInfo.DateCreated = model.DateCreated;
//            stampInfo.DateUpdated = model.DateUpdated;

//            return stampInfo;
//        }

//    }

//    public class StampInfo
//    {
//        public bool IsDeleted { get; set; }
//        public DateTime? DateCreated { get; set; }
//        public DateTime? DateUpdated { get; set; }

//        public string CreatedBy { get; set; }
//        public string UpdatedBy { get; set; }
//    }

//}
