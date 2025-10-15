using Xunit;
using RobotCleaner;
using System.Linq;

namespace midterm_mock.Tests
{
    public class SpiralAndPerimeterStrategyTests
    {
        private class TestMap : Map
        {
            public bool[,] Visited;

            public TestMap(int width, int height) : base(width, height)
            {
                Visited = new bool[width, height];
            }

            public new void Clean(int x, int y)
            {
                base.Clean(x, y);
                if (IsInBounds(x, y))
                    Visited[x, y] = true;
            }
        }

        [Fact]
        public void SpiralStrategy_Should_Clean_All_Dirt()
        {
            var map = new TestMap(5, 5);
            map.AddDirt(2, 2);
            map.AddDirt(4, 4);
            map.AddObstacle(1, 1);

            var strategy = new SpiralStrategy();
            var robot = new Robot(map, strategy);

            robot.StartCleaning();

            Assert.True(map.Visited[2, 2]);
            Assert.True(map.Visited[4, 4]);
            Assert.False(map.IsObstacle(1, 1));
        }

        [Fact]
        public void SpiralStrategy_Should_Not_Move_Out_Of_Bounds()
        {
            var map = new TestMap(6, 6);
            var strategy = new SpiralStrategy();
            var robot = new Robot(map, strategy);

            robot.StartCleaning();

            Assert.InRange(robot.X, 0, map.Width - 1);
            Assert.InRange(robot.Y, 0, map.Height - 1);
        }

        [Fact]
        public void PerimeterHugger_Should_Clean_Outer_Border()
        {
            var map = new TestMap(4, 4);
            var strategy = new PerimeterHuggerStrategy();
            var robot = new Robot(map, strategy);

            robot.StartCleaning();

            for (int x = 0; x < map.Width; x++)
            {
                Assert.True(map.Visited[x, 0]);
                Assert.True(map.Visited[x, map.Height - 1]);
            }

            for (int y = 0; y < map.Height; y++)
            {
                Assert.True(map.Visited[0, y]);
                Assert.True(map.Visited[map.Width - 1, y]);
            }
        }

        [Fact]
        public void PerimeterHugger_Should_Not_Enter_Obstacle()
        {
            var map = new TestMap(5, 5);
            map.AddObstacle(0, 0);
            var strategy = new PerimeterHuggerStrategy();
            var robot = new Robot(map, strategy);

            robot.StartCleaning();

            Assert.False(map.Visited[0, 0]);
        }
    }
}
