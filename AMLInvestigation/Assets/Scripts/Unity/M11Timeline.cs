using System;
using System.Collections.Generic;
using System.Linq;

namespace AmlTrainer.Unity
{
    // Clock-independent UI timeline. Runtime supplies unscaled delta; tests supply fixed steps.
    public sealed class M11Timeline
    {
        sealed class Track {public float Elapsed,Delay,Duration;public Action<float> Sample;public Action Done;}
        readonly Dictionary<object,Track> tracks=new Dictionary<object,Track>();
        public int Count=>tracks.Count;
        public void Play(object key,float duration,Action<float> sample,Action done=null,float delay=0)
        {
            tracks.Remove(key);sample(0);
            if(duration<=0&&delay<=0){sample(1);done?.Invoke();return;}
            tracks[key]=new Track{Duration=duration,Delay=delay,Sample=sample,Done=done};
        }
        public void Tick(float delta)
        {
            foreach(var entry in tracks.ToArray())
            {
                if(!tracks.TryGetValue(entry.Key,out var current)||current!=entry.Value)continue;
                current.Elapsed+=Math.Max(0,delta);if(current.Elapsed<current.Delay)continue;
                float t=current.Duration<=0?1:Math.Min(1,(current.Elapsed-current.Delay)/current.Duration);
                current.Sample(t);
                if(t>=1){tracks.Remove(entry.Key);current.Done?.Invoke();}
            }
        }
        public void Cancel(object key){tracks.Remove(key);}
        public void Clear(){tracks.Clear();}
        public void FinishAll()
        {
            // Remove before callbacks so finishing a track cannot erase a newly scheduled one.
            var snapshot=tracks.Values.ToArray();tracks.Clear();foreach(var track in snapshot){track.Sample(1);track.Done?.Invoke();}
        }
    }
}
