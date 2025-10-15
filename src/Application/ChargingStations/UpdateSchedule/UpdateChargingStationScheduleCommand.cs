/*
 * -----------------------------------------------------------
 * File:     UpdateChargingStationScheduleCommand.cs
 * Purpose:  Command for updating a charging station's operating schedule.
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using MongoDB.Bson;

namespace Application.ChargingStations.UpdateSchedule;

public sealed record UpdateChargingStationScheduleCommand(
    ObjectId Id,
    List<DailySchedule> Schedule
) : ICommand;

