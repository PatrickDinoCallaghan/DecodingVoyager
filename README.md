
In 1977, NASA launched Voyager 1 and Voyager 2 to explore the outer Solar System. On the off chance that an alien civilisation might one day intercept either of these spacecraft, a gold-plated copper record was included with each, containing music, spoken greetings, the general sounds of life on Earth and a series of images encoded as audio signals.

The hope was that this information might serve as a sort of introduction to any intelligent life that happened to come across it. Our way of saying hello, we're here (or at least we were here), and here's a little bit about ourselves.

Engraved on the protective cover of the record was a visual guide explaining how to play it and decode the images, using what were intended to be universal points of reference. 

This project was a fun little weekend experiment to see whether, assuming the instructions on the cover weren't particularly helpful to an alien civilisation, we could reconstruct the images ourselves.

<p align="center">
  <a href="docs/voyager-disc.jpg"><img src="docs/voyager-disc.jpg" width="47%" alt="The Voyager Golden Record, labelled The Sounds of Earth"></a>
  <a href="docs/voyager-instructions.jpg"><img src="docs/voyager-instructions.jpg" width="47%" alt="The engraved cover showing how to play the record and reconstruct its pictures"></a>
  <br>
  <em>The Golden Record and the instructions engraved on its cover. Images courtesy of NASA/JPL.</em>
  <br>
  <a href="https://science.nasa.gov/mission/voyager/golden-record-cover/">NASA’s guide to the diagrams</a>
</p>


<h1 align="center">Decoding Voyager</h1>

I don't think the Golden Record "cover diagram" would necessarily be that helpful to an alien civilisation. The hyperfine transition of a hydrogen atom being used as a universal unit of measurement, for example. I understand the logic, hydrogen being the most abundant element in the universe and all that, but it just seems like quite a leap to expect another civilisation to recognise what we're trying to communicate through that diagram.

**What I do think is more plausible is that they would work it out through experimentation.**

The record itself and the stylus kept on the spacecraft are simple and mechanical enough that I think there's a reasonable possibility they could figure out how to play it, particularly with the illustration on the cover.

Once played, they would encounter sounds with recognisable patterns, repetition, rhythm and structure. They wouldn't necessarily find the music pleasant in the way we do, but they could recognise that it contains deliberately organised information.

They would also encounter what initially appears to be static, which is actually the encoded image data. Having already established that the record contains meaningful information, I think there's a reasonable chance they would investigate this further, particularly given that the waveform and its structure correspond to parts of the cover diagram.

At that point, the diagram becomes less of an instruction manual and more of a reference against something they've already physically observed.

I still think the odds of any of this actually happening are incredibly low, obviously. But I think decoding the record through experimentation, pattern recognition and gradually establishing context is far more plausible than expecting them to understand our intended explanations from the outset.

---

Let's keep a healthy suspension of disbelief, but like any good hard science fiction, let's try to minimise the amount of disbelief required as much as possible.

First, let's assume our aliens haven't come to the entirely reasonable conclusion that this side of the disc is broken and given up. Instead, they're wondering whether what appears to be static contains some sort of encoded information.

Rather than implementing a decoder based on the instructions given on the cover, let's assume we don't know the original image dimensions, scan rate, etc. Let's see how much of this we can derive from the mathematical relationships within the static itself.

> A small sidebar, back on Earth we don't actually have the Golden Record. I can't afford to buy one. (Any potential employers reading this, feel free to remedy this unthinkable poverty with a generous offer.)
>
> I can, however, download the MP3, success! There is, however, a small problem with this. The static on the MP3 contains two channels within the same file, left and right, both representing entirely different sets of data. Now, we have the rather convenient advantage of actually knowing what "stereo" is, so it's relatively easy for us to recognise this and split them up. Our aliens, however, would first need to establish that the movement of the stylus on the B-side of the record represents two independent sources of information, unlike the A-side, both of which need to be analysed separately. This takes a bit of a leap.... so, fingers crossed, I guess? Godspeed.

Ok, having done this, we need to establish whether there is some sort of structure within the static, and whether the nature of that structure can give us an indication of what type of data it represents.

We do this with our "[`FindRepetition`](DecodingVoyager/Scan.cs)" method. The logic here is that if the data did contain 2d spatial info (images), neighbouring scan lines would, by their nature, tend to contain similar information. Fingers crossed, our aliens have some means of perceiving and interpreting images in the first place.

By comparing the waveform against itself at different intervals, we can identify where that similarity is strongest. What we find is a consistent interval at which neighbouring sections of the waveform resemble one another.

Text or other forms of sequential data, for example, wouldn't necessarily exhibit this same spatial relationship. So this is our first tipoff that we're potentially looking at something two-dimensional encoded into a one-dimensional signal, rather than just static.

This doesn't necessarily 100% prove that the data represents an image, but it gives us a somewhat logical basis for exploring that possibility. We've not only discovered a structure within the static, but also gained some indication of what type of information that structure might represent.

We find that the information has a tendency to repeat at approximately every x interval, consistent btw, with how a two-dimensional image might behave when encoded into a one-dimensional signal. *A possible scanline?* He says, hand fatigued from all the waving.

Now that we've established a potential scan line length, we need to look for interruptions in that recurring pattern. If the data does contain a series of images, we'd expect the relationship between neighbouring scan lines to break down between one image and the next.

By identifying these interruptions and looking at where the similarities between scan lines begin to disappear, we can start to establish where individual images begin and end, and how many scan lines make up an image.

At this point, we have enough information to construct a two-dimensional grid; our images. We can then experiment with interpreting the amplitude of the waveform as pixel shade, essentially turning the waveform into a grid of pixels and displaying the resulting image.

All of this still makes quite a few assumptions, obviously. We're hoping convergent evolution does a lot of the heavy lifting here. They would need some means of perceiving or interpreting spatial information, and presumably some form of technology that allows them to experiment with and analyse signals in a similar way to us.

And, much to my delight, it actually worked! If you fancy having a go yourself, open the solution in Visual Studio and hit F5. Once the application has finished analysing the recording, you can flick through the images it's managed to reconstruct from both channels. The first image you should encounter is a rather unremarkable circle. Which, if you have another look at the cover diagram, should look somewhat familiar!

**The interesting thing, though, is that none of the mathematical relationships we've used to reconstruct the images are particularly human.** They exist within the data itself, regardless of who or what is observing it. Instead of relying on them understanding what we're trying to tell them we can hope the process of decoding the information might gradually give them the context required to interpret what we are communicating.

