using NUnit.Framework;
using Domains;
using UnityEngine;
using System.Reflection;

namespace Tests
{
    public class DomainTest_PlaneTest
    {
        /// <summary>
        /// ヘビを生成します
        /// </summary>
        /// <param name="height">初期値の高さ</param>
        /// <param name="time">実行する時間</param>
        /// <returns></returns>
        public Snake SnakeInstance(float height, float time)
        {
            FakeTimeProvider timeProvider = new FakeTimeProvider { DeltaTime = time };
            SnakeHeightRangeValue snakeHeightRangeValue = ScriptableObject.CreateInstance<SnakeHeightRangeValue>();
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(SnakeHeightRangeValue).GetField("min_value", flags).SetValue(snakeHeightRangeValue, 0f);
            typeof(SnakeHeightRangeValue).GetField("max_value", flags).SetValue(snakeHeightRangeValue, 10f);
            SnakeHeightFactory snakeHeightFactory = new SnakeHeightFactory(snakeHeightRangeValue);
            SnakeInitValue snakeInitValue = ScriptableObject.CreateInstance<SnakeInitValue>();
            typeof(SnakeInitValue).GetField("height", flags).SetValue(snakeInitValue, height);
            typeof(SnakeInitValue).GetField("max_speed", flags).SetValue(snakeInitValue, 5);
            SnakeFactory snakeFactory = new SnakeFactory();
            return snakeFactory.Create(snakeHeightFactory, timeProvider, snakeInitValue);
        }
        [Test]
        public void 声を入力したら上昇する()
        {
            Snake snake = SnakeInstance(0f, 0.04f);
            snake.UpHeight(new VoiceVolume(0.5f));
            Assert.Greater(snake.SnakeHeight.Value.Value, 0f);
        }
        [Test]
        public void ヘビの頭が0でないかつ声を入力した時下降する()
        {
            Snake snake = SnakeInstance(0f, 0.04f);
            snake.UpHeight(new VoiceVolume(0.5f));
            float top_height = snake.SnakeHeight.Value.Value;
            snake.DownHeight();
            Assert.Less(snake.SnakeHeight.Value.Value, top_height);
        }
        [Test]
        public void ヘビの頭が0かつ声を入力していない時動かない()
        {
            Snake snake = SnakeInstance(0f, 0.04f);
            snake.DownHeight();
            Assert.AreEqual(0f, snake.SnakeHeight.Value.Value);
        }
        [Test]
        public void ヘビの頭が最大値かつ声を入力した時動かない()
        {
            Snake snake = SnakeInstance(10f, 0.04f);
            snake.UpHeight(new VoiceVolume(0.5f));
            Assert.AreEqual(10f, snake.SnakeHeight.Value.Value);
        }
        [Test]
        public void 声の大きさを変えると高さの変化量が変わる()
        {
            Snake snake1 = SnakeInstance(0f, 0.04f);
            snake1.UpHeight(new VoiceVolume(0.8f));
            Snake snake2 = SnakeInstance(0f, 0.04f);
            snake1.UpHeight(new VoiceVolume(0.5f));
            Assert.Greater(snake1.SnakeHeight.Value.Value, snake2.SnakeHeight.Value.Value);
        }
    }

}