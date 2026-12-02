using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("Learning C#", "Programming With Mosh", 600);
        Video video2 = new Video("How to Play Piano", "Piano Lessons", 900);
        Video video3 = new Video("Football Skills", "Football Academy", 480);

        // Comments for Video 1
        video1.AddComment(new Comment("Roland", "This tutorial is very helpful!"));
        video1.AddComment(new Comment("John", "I learned a lot from this."));
        video1.AddComment(new Comment("Mary", "Great explanation."));

        // Comments for Video 2
        video2.AddComment(new Comment("David", "I love playing piano!"));
        video2.AddComment(new Comment("Grace", "This helped me improve."));
        video2.AddComment(new Comment("Peter", "Amazing lesson."));

        // Comments for Video 3
        video3.AddComment(new Comment("James", "Great football skills!"));
        video3.AddComment(new Comment("Paul", "I want to learn this."));
        video3.AddComment(new Comment("Daniel", "Very impressive."));

        // Store videos in a list
        List<Video> videos = new List<Video>();
        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        // Display all videos
        foreach (Video video in videos)
        {
            Console.WriteLine("==============================");
            video.DisplayVideoInfo();
            Console.WriteLine();
        }
    }
}