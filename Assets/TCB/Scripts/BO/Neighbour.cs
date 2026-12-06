using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCB.BO
{

    public class Neighbour
    {
        Map Map;
        int X, Y;
        public int[,] Mm => Map.Matrix;

        public Neighbour(int x, int y, Map map)
        {
            Map = map;
            X = x;
            Y = y;
        }

        public bool HasTop
        {
            get
            {
                if (Y == Map.High - 1) return false;
                if (Mm[X, Y + 1] == 1) return true;
                return false;
            }
        }

        public bool HasTopRight
        {
            get
            {
                if (Y == Map.High - 1 || X == Map.Width - 1) return false;
                if (Mm[X + 1, Y + 1] == 1) return true;
                return false;
            }
        }

        public bool HasRight
        {
            get
            {
                if (X == Map.Width - 1) return false;
                if (Mm[X + 1, Y] == 1) return true;
                return false;
            }
        }

        public bool HasBottomRight
        {
            get
            {
                if (Y == 0 || X == Map.Width - 1) return false;
                if (Mm[X + 1, Y - 1] == 1) return true;
                return false;
            }
        }

        public bool HasBottom
        {
            get
            {
                if (Y == 0) return false;
                if (Mm[X, Y - 1] == 1) return true;
                return false;
            }
        }

        public bool HasBottomLeft
        {
            get
            {
                if (Y == 0 || X == 0) return false;
                if (Mm[X - 1, Y - 1] == 1) return true;
                return false;
            }
        }

        public bool HasLeft
        {
            get
            {
                if (X == 0) return false;
                if (Mm[X - 1, Y] == 1) return true;
                return false;
            }
        }

        public bool HasTopLeft
        {
            get
            {
                if (X == 0 || Y == Map.High - 1) return false;
                if (Mm[X - 1, Y + 1] == 1) return true;
                return false;
            }
        }

        public bool Has2Horizontal
        {
            get
            {
                if (Count > 2) return false;
                if (HasLeft && HasRight) return true;
                return false;
            }
        }

        public bool Has2Vertical
        {
            get
            {
                if (Count > 2) return false;
                if (HasTop && HasBottom) return true;
                return false;
            }
        }

        public bool Has2Bottom
        {
            get
            {
                if (Count > 2) return false;
                if (HasBottom && HasRight) return true;
                return false;
            }
        }

        public bool Has2Left
        {
            get
            {
                if (Count > 2) return false;
                if (HasBottom && HasLeft) return true;
                return false;
            }
        }

        public bool Has2Top
        {
            get
            {
                if (Count > 2) return false;
                if (HasTop && HasLeft) return true;
                return false;
            }
        }

        public bool Has2Right
        {
            get
            {
                if (Count > 2) return false;
                if (HasTop && HasRight) return true;
                return false;
            }
        }

        public bool Has3Bottom
        {
            get
            {
                if (Count > 3) return false;
                if (HasBottom && HasLeft && HasRight) return true;
                return false;
            }
        }

        public bool Has3Left
        {
            get
            {
                if (Count > 3) return false;
                if (HasBottom && HasLeft && HasTop) return true;
                return false;
            }
        }

        public bool Has3Top
        {
            get
            {
                if (Count > 3) return false;
                if (HasTop && HasLeft && HasRight) return true;
                return false;
            }
        }

        public bool Has3Right
        {
            get
            {
                if (Count > 3) return false;
                if (HasTop && HasRight && HasBottom) return true;
                return false;
            }
        }

        public bool HasStop
        {
            get
            {
                if (HasStopBottom || HasStopLeft || HasStopTop || HasStopRight) return true;
                return false;
            }
        }

        public bool HasStopBottom
        {
            get
            {
                if (Count > 2) return false;
                if (Has2Vertical && HasTopLeft && HasTopRight) return true;
                return false;
            }
        }

        public bool HasStopLeft
        {
            get
            {
                if (Count > 2) return false;
                if (Has2Horizontal && HasTopRight && HasBottomRight) return true;
                return false;
            }
        }

        public bool HasStopTop
        {
            get
            {
                if (Count > 2) return false;
                if (Has2Vertical && HasBottomRight && HasBottomLeft) return true;
                return false;
            }
        }

        public bool HasStopRight
        {
            get
            {
                if (Count > 2) return false;
                if (Has2Horizontal && HasBottomLeft && HasTopLeft) return true;
                return false;
            }
        }

        public int Count
        {
            get
            {
                var c = 0;
                if (HasTop) ++c;
                //if (HasTopRight) ++c;
                if (HasRight) ++c;
                //if (HasBottomRight) ++c;
                if (HasBottom) ++c;
                //if (HasBottomLeft) ++c;
                if (HasLeft) ++c;
                //if (HasTopLeft) ++c;
                return c;
            }
        }
    }
}
