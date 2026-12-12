using RideSync.Domain.Entities;

namespace RideSync.Web.Models.ViewModels;

/// Trip-history page model. Single responsibility: carry the user's ride list to the History view.
public class HistoryVm { public List<Ride> Rides { get; set; } = []; }
