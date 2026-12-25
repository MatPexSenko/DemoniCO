using System;

namespace Game.GameEntities
{
    public enum TeamType
    {
        ALLIES = 0,
        ENEMIES = 1,
    }
    public sealed class TeamComponent
    {
        public event Action<TeamType> OnTeamChanged;

        private TeamType _team;

        public TeamType Team => _team;

        public TeamComponent(TeamType initialTeam)
        {
            _team = initialTeam;
        }

        public void SetTeam(TeamType team)
        {
            if (_team == team)
                return;

            _team = team;
            OnTeamChanged?.Invoke(_team);
        }

        public bool IsSameTeam(TeamType team)
        {
            return _team == team;
        }

        public bool IsEnemy(TeamType team)
        {
            return _team != team;
        }
    }
}