namespace C__Preply;

class Bug
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Module { get; set; } = "";
        public int Severity { get; set; } // 1 — критический, 4 - низкий
        public bool IsOpen { get; set; } // true — баг ещё неисправлен
        public double HoursToFix { get; set; } // оценка в часах
    }

