using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using WPF_Football_Manager.DAL;
using WPF_Football_Manager.Models;
using FootballMatch = WPF_Football_Manager.Models.Match;

namespace WPF_Football_Manager.BLL
{
    public class LeaguesService
    {
        private readonly LeaguesRepository _leagueRepo = new LeaguesRepository();
        private readonly LeagueTeamsRepository _teamsRepo = new LeagueTeamsRepository();
        private readonly MatchesRepository _matchRepo = new MatchesRepository();

        public DataTable GetLeagues() => _leagueRepo.GetAll();

        public bool SaveLeague(League league, bool isNew, out string message)
        {
            if (string.IsNullOrWhiteSpace(league.Name))
            {
                message = "Името на лигата не може да бъде празно!";
                return false;
            }

            if (!Regex.IsMatch(league.Season, @"^\d{4}/\d{4}$"))
            {
                message = "Сезонът трябва да бъде във формат ГГГГ/ГГГГ (напр. 2026/2027)!";
                return false;
            }

            try
            {
                if (isNew)
                {
                    _leagueRepo.Add(league);
                }
                else
                {
                    _leagueRepo.Update(league);
                }

                message = "Успешен запис!";
                return true;
            }
            catch (Exception ex)
            {
                message = "Грешка при запис: " + ex.Message;
                return false;
            }
        }

        public void DeleteLeague(int id) => _leagueRepo.Delete(id);

        public DataTable GetParticipants(int leagueId) => _teamsRepo.GetParticipants(leagueId);

        public DataTable GetAvailableClubs(int leagueId) => _teamsRepo.GetAvailableClubs(leagueId);

        public void AddClubToLeague(int leagueId, int clubId) => _teamsRepo.AddClubToLeague(leagueId, clubId);

        public void RemoveClubFromLeague(int leagueId, int clubId) => _teamsRepo.RemoveClubFromLeague(leagueId, clubId);

        public DataTable GetSchedule(int leagueId) => _matchRepo.GetMatchesByLeague(leagueId);

        public void UpdateMatchResult(FootballMatch match) => _matchRepo.Update(match);

        public bool GenerateFullSchedule(int leagueId, out string message)
        {
            try
            {
                DataTable dtTeams = _teamsRepo.GetParticipants(leagueId);
                var teamIds = new List<int>();

                foreach (DataRow row in dtTeams.Rows)
                {
                    teamIds.Add(Convert.ToInt32(row["id"]));
                }

                if (teamIds.Count < 2)
                {
                    message = "Трябва да има поне 2 отбора за генериране на програма!";
                    return false;
                }

                _matchRepo.DeleteByLeague(leagueId);
                List<FootballMatch> schedule = CreateRoundRobin(leagueId, teamIds);
                _matchRepo.SaveMatches(schedule);

                message = $"Програмата е генерирана! Общо кръгове: {schedule.Max(m => m.RoundNo)}";
                return true;
            }
            catch (Exception ex)
            {
                message = "Грешка: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Генерира двукръгов график ("всеки срещу всеки" като домакин и гост) по метода на Бергер.
        /// При нечетен брой отбори се добавя фиктивен отбор (-1), който обозначава почиващ тим в кръга.
        /// </summary>
        private static List<FootballMatch> CreateRoundRobin(int leagueId, List<int> teams)
        {
            var firstHalfMatches = new List<FootballMatch>();
            var rotationList = new List<int>(teams);

            if (rotationList.Count % 2 != 0)
            {
                rotationList.Add(-1);
            }

            int numTeams = rotationList.Count;
            int roundsPerHalf = numTeams - 1;
            int matchesPerRound = numTeams / 2;

            // Намираме първата предстояща събота за старт на първенството
            DateTime today = DateTime.Today;
            int daysUntilSaturday = ((int)DayOfWeek.Saturday - (int)today.DayOfWeek + 7) % 7;
            DateTime firstSaturday = today.AddDays(daysUntilSaturday);

            for (int round = 0; round < roundsPerHalf; round++)
            {
                DateTime roundDate = firstSaturday.AddDays(round * 7);

                for (int i = 0; i < matchesPerRound; i++)
                {
                    int home = rotationList[i];
                    int away = rotationList[numTeams - 1 - i];

                    if (home != -1 && away != -1)
                    {
                        firstHalfMatches.Add(new FootballMatch
                        {
                            LeagueId = leagueId,
                            RoundNo = round + 1,
                            HomeTeamId = home,
                            AwayTeamId = away,
                            MatchDate = roundDate
                        });
                    }
                }

                // Фиксираме първия елемент (индекс 0) и завъртаме останалите по часовниковата стрелка
                int lastTeam = rotationList[numTeams - 1];
                rotationList.RemoveAt(numTeams - 1);
                rotationList.Insert(1, lastTeam);
            }

            // Втори полусезон: обръщаме домакинствата и изместваме датите с продължителността на първия полусезон
            var secondHalfMatches = firstHalfMatches.Select(m => new FootballMatch
            {
                LeagueId = leagueId,
                RoundNo = m.RoundNo + roundsPerHalf,
                HomeTeamId = m.AwayTeamId,
                AwayTeamId = m.HomeTeamId,
                MatchDate = m.MatchDate!.Value.AddDays(roundsPerHalf * 7)
            }).ToList();

            return firstHalfMatches.Concat(secondHalfMatches).ToList();
        }
    }
}
