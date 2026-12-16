using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using WPF_Football_Manager.DAL;
using WPF_Football_Manager.Models;

namespace WPF_Football_Manager.BLL
{
    public class StandingsService
    {
        private readonly MatchesRepository _matchesRepo = new MatchesRepository();
        private readonly LeaguesService _leaguesService = new LeaguesService();

        /// <summary>
        /// Изчислява временното класиране за дадена лига и подрежда отборите по:
        /// 1) Точки, 2) Баланс в директните срещи, 3) Голова разлика, 4) Общо вкарани голове.
        /// </summary>
        public List<Standing> GetStandings(int leagueId)
        {
            DataTable dtClubs = _leaguesService.GetParticipants(leagueId);
            var standingsMap = new Dictionary<int, Standing>();

            // Инициализираме запис за всеки участник, за да присъстват и отборите с 0 изиграни мача
            foreach (DataRow row in dtClubs.Rows)
            {
                int clubId = Convert.ToInt32(row["id"]);
                standingsMap[clubId] = new Standing
                {
                    ClubId = clubId,
                    ClubName = row["name"]?.ToString() ?? string.Empty
                };
            }

            DataTable dtMatches = _matchesRepo.GetMatchesByLeague(leagueId);
            var playedMatches = new List<DataRow>();

            foreach (DataRow row in dtMatches.Rows)
            {
                if (!Convert.ToBoolean(row["is_played"]))
                {
                    continue;
                }

                playedMatches.Add(row);

                int homeId = Convert.ToInt32(row["home_team_id"]);
                int awayId = Convert.ToInt32(row["away_team_id"]);
                int homeScore = Convert.ToInt32(row["home_score"]);
                int awayScore = Convert.ToInt32(row["away_score"]);

                if (!standingsMap.TryGetValue(homeId, out Standing? homeTeam) ||
                    !standingsMap.TryGetValue(awayId, out Standing? awayTeam))
                {
                    continue;
                }

                homeTeam.MatchesPlayed++;
                awayTeam.MatchesPlayed++;

                homeTeam.GoalsFor += homeScore;
                homeTeam.GoalsAgainst += awayScore;

                awayTeam.GoalsFor += awayScore;
                awayTeam.GoalsAgainst += homeScore;

                if (homeScore > awayScore)
                {
                    homeTeam.Wins++;
                    awayTeam.Losses++;
                }
                else if (homeScore == awayScore)
                {
                    homeTeam.Draws++;
                    awayTeam.Draws++;
                }
                else
                {
                    homeTeam.Losses++;
                    awayTeam.Wins++;
                }
            }

            List<Standing> standingsList = standingsMap.Values.ToList();

            standingsList.Sort((teamA, teamB) =>
            {
                int pointsCompare = teamB.Points.CompareTo(teamA.Points);
                if (pointsCompare != 0)
                {
                    return pointsCompare;
                }

                int headToHeadCompare = CompareHeadToHead(teamA.ClubId, teamB.ClubId, playedMatches);
                if (headToHeadCompare != 0)
                {
                    return headToHeadCompare;
                }

                int goalDiffCompare = teamB.GoalDifference.CompareTo(teamA.GoalDifference);
                if (goalDiffCompare != 0)
                {
                    return goalDiffCompare;
                }

                return teamB.GoalsFor.CompareTo(teamA.GoalsFor);
            });

            return standingsList;
        }

        /// <summary>
        /// Сравнява спечелените точки само от директните мачове между два отбора с равни точки.
        /// </summary>
        private static int CompareHeadToHead(int teamAId, int teamBId, List<DataRow> playedMatches)
        {
            int teamAPoints = 0;
            int teamBPoints = 0;

            foreach (DataRow match in playedMatches)
            {
                int homeId = Convert.ToInt32(match["home_team_id"]);
                int awayId = Convert.ToInt32(match["away_team_id"]);
                int homeScore = Convert.ToInt32(match["home_score"]);
                int awayScore = Convert.ToInt32(match["away_score"]);

                if (homeId == teamAId && awayId == teamBId)
                {
                    if (homeScore > awayScore) teamAPoints += 3;
                    else if (homeScore == awayScore) { teamAPoints += 1; teamBPoints += 1; }
                    else teamBPoints += 3;
                }
                else if (homeId == teamBId && awayId == teamAId)
                {
                    if (homeScore > awayScore) teamBPoints += 3;
                    else if (homeScore == awayScore) { teamAPoints += 1; teamBPoints += 1; }
                    else teamAPoints += 3;
                }
            }

            return teamBPoints.CompareTo(teamAPoints);
        }
    }
}
