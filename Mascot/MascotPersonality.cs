using System;

namespace MiniOS.Mascot
{
    public class MascotPersonality
    {
        private readonly Random rng = new();

        public string Name { get; } = "Mochi";

        private static readonly string[] SpontaneousLines =
        {
            "hiii!",
            "psst... look at me!",
            "hehe, you found me.",
            "what are we doing today?",
            "I'm just floating around.",
            "boop!",
            "don't mind me!",
            "hello, human.",
            "I saw that!",
            "can we take a break?",
            "I have absolutely no idea what's happening.",
            "hehehehe.",
            "squishy mode: active~"
        };

        private static readonly string[] PetLines =
        {
            "ehehe~ that's nice ♡",
            "purr... wait I'm a jelly!",
            "more headpats pls ♡",
            "feeling so cozy!"
        };

        private static readonly string[] FeedLines =
        {
            "nom nom nom! yummy!",
            "starberry snack!! ♡",
            "best treat ever!",
            "my jelly feels sparkly!"
        };

        private static readonly string[] ClickLines =
        {
            "boop!",
            "hehe, tickles!",
            "click me again!",
            "boing~!",
            "that was fun!"
        };

        private static readonly string[] HeadClickLines =
        {
            "eep! my antennae!",
            "whoa! surprise!",
            "booped my noggin!"
        };

        private static readonly string[] BodyClickLines =
        {
            "squiiish~!",
            "boingy jelly!",
            "soft & bouncy!"
        };

        private static readonly string[] HyperLines =
        {
            "WOOHOO!! MAXIMUM SQUISH!!",
            "HYPER MOCHI MODE!!",
            "I CANNOT STOP BOUNCING!!"
        };

        private static readonly string[] WakeLines =
        {
            "wh-wha?! I'm awake!",
            "oh! you're back!",
            "5 more minutes... ok hi!"
        };

        private static readonly string[] SleepLines =
        {
            "I think I need a nap...",
            "floating to dreamland...",
            "zzz... soft clouds..."
        };

        private static readonly string[] SneezeLines =
        {
            "achoo!! ...excuse me!",
            "pff-choo! dusty pixels!"
        };

        private static readonly string[] DragLines =
        {
            "wheee! I'm flying!",
            "whoa careful, I'm squishy!",
            "up up and away~"
        };

        public (string greeting, MascotMood mood, bool shouldYawn) GetTimeBasedGreeting()
        {
            int hour = DateTime.Now.Hour;

            if (hour >= 5 && hour < 12)
                return ("good morning! let's have a cozy day ♡", MascotMood.Happy, false);

            if (hour >= 12 && hour < 17)
                return ("good afternoon~ ready to play?", MascotMood.Playful, false);

            if (hour >= 17 && hour < 22)
                return ("cozy evening vibes~ just floating.", MascotMood.Curious, false);

            return ("*yawn* it's late... sleepy time...", MascotMood.Sleepy, true);
        }

        public string GetStatusGreeting()
        {
            int hour = DateTime.Now.Hour;
            if (hour >= 5 && hour < 12) return "Good morning, human! ♡";
            if (hour >= 12 && hour < 17) return "Sunny afternoon energy~";
            if (hour >= 17 && hour < 22) return "Relaxed evening float.";
            return "Late night cozy mode... zzz";
        }

        public string PickSpontaneous() => SpontaneousLines[rng.Next(SpontaneousLines.Length)];
        public string PickPet() => PetLines[rng.Next(PetLines.Length)];
        public string PickFeed() => FeedLines[rng.Next(FeedLines.Length)];
        public string PickClick() => ClickLines[rng.Next(ClickLines.Length)];
        public string PickHeadClick() => HeadClickLines[rng.Next(HeadClickLines.Length)];
        public string PickBodyClick() => BodyClickLines[rng.Next(BodyClickLines.Length)];
        public string PickHyper() => HyperLines[rng.Next(HyperLines.Length)];
        public string PickWake() => WakeLines[rng.Next(WakeLines.Length)];
        public string PickSleep() => SleepLines[rng.Next(SleepLines.Length)];
        public string PickSneeze() => SneezeLines[rng.Next(SneezeLines.Length)];
        public string PickDrag() => DragLines[rng.Next(DragLines.Length)];
    }
}