using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProposalSchedulerAPI.Models;
using System.Data;
using System.Diagnostics.Metrics;
using System.Numerics;

namespace ProposalSchedulerAPI.DAL
{
    public class PropsalsDAL
    {
        BaseDataBaseManager dataBaseManager;

        public PropsalsDAL(BaseDataBaseManager dbNanager)
        {
            dataBaseManager = dbNanager;
        }

        public List<PropsalsModel> GetAllPropsals()
        {
            try
            {
                List<PropsalsModel> proposals = new List<PropsalsModel>();
                List<propsalNoImages> proposalNoImges = dataBaseManager.GetListFromSQL<propsalNoImages>("GetAllPropsals", CommandType.StoredProcedure);
                proposals = proposalNoImges.Select(b => new PropsalsModel
                {
                    id = b.id,
                    title = b.title,
                    description = b.description,
                    price = b.price,
                    images = getImagesById(b.id)
                }).ToList();

               // proposals.ForEach(p => p.images = getImagesById(p.id));
                return proposals;
            }
             
            catch (Exception e)
            {
                throw e;
            }
        }

        public List<string> getImagesById(int id) 
        {
            List<ImageDTO> imageObjects = dataBaseManager.GetListFromSQL<ImageDTO>(
              "GetImagesById", CommandType.StoredProcedure,
              BaseDataBaseManager.CreateParameter("@id", id)
  );

            return imageObjects.Select(i => i.ImageUrl).ToList();
        }
        public PropsalsModel GetPropById(int id)
        {
            DataTable dt = dataBaseManager.GetDataTable(
                "GetPropById", CommandType.StoredProcedure,
                BaseDataBaseManager.CreateParameter("@id", id));

            var list = BaseDataBaseManager.ConvertDataTableToGenericList<PropsalsModel>(dt);
            var propsal = list.FirstOrDefault();

            return propsal;
        }


    }
}
