/*******************************************************************
 * Name: Lettizia Diaz de Leon
 * Date: 12/01/2026
 * Assignment: SDC320 Course Project - Week 4 (Phase 4)
 *
 * Purpose: IReviewable is the INTERFACE for anything that goes through
 * a review. Week 2 defined GetReviewSummary(); Week 3 adds the review
 * actions (approve, request a revision, reject) and the review due date.
 * It contains no properties or implementation.
*/
public interface IReviewable
{
    string GetReviewSummary();
    void Approve();
    void RequestRevision(string comments);
    void Reject(string reason);
    DateTime GetReviewDueDate();
}
