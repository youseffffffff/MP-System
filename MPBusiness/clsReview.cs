using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsReview
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsReviewDTO ReviewDTO
        {
            get
            {
                return new clsReviewDTO(this.ReviewID, this.Rating, this.Comment, this.BuyerID, this.ProductID, this.ReviewDate);
            }
        }

        public int ReviewID { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public int BuyerID { get; set; }
        public int ProductID { get; set; }
        public DateTime ReviewDate { get; set; }


        public clsReview(clsReviewDTO ReviewDTO, enMode Mode = enMode.AddNew)
        {
            this.ReviewID = ReviewDTO.ReviewID;
            this.Rating = ReviewDTO.Rating;
            this.Comment = ReviewDTO.ReviewText;
            this.BuyerID = ReviewDTO.BuyerID;
            this.ProductID = ReviewDTO.ProductID;
            this.ReviewDate = ReviewDTO.ReviewDate;

            this.Mode = Mode;
        }

        private async Task<bool> _AddReview()
        {
            this.ReviewID = await clsReviews.AddReview(ReviewDTO);
            return (this.ReviewID != -1);
        }

        private async Task<bool> _UpdateReview()
        {
            return await clsReviews.UpdateReview(ReviewDTO);
        }

        public static async Task<List<clsReviewDTO>> GetAllReviews()
        {
            return await clsReviews.GetAllReviews();
        }
        public static async Task<List<clsReviewDTO>> GetAllReviewsForProduct(int ProductID)
        {
            return await clsReviews.GetAllReviewsForProduct(ProductID);
        }
        public static async Task<List<clsReviewDTO>> GetAllReviewsForBuyer(int BuyerID)
        {
            return await clsReviews.GetAllReviewsForBuyer(BuyerID);

        }
        public static async Task<clsReview> Find(int ID)
        {
            clsReviewDTO ReviewDTO = await clsReviews.GetReviewByID(ID);

            if (ReviewDTO != null)
                return new clsReview(ReviewDTO, enMode.Update);
            else
                return null;
        }

        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddReview())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return await _UpdateReview();
            }

            return false;
        }

        public static async Task<bool> DeleteReview(int ID)
        {
            return await clsReviews.DeleteReview(ID);
        }
    }
}