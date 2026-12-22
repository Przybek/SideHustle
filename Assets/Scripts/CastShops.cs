// Handwritten people: everybody who stands behind a counter. See Cast.cs for the format.
public static partial class People {
    const string Shops=@"
@dee 1 | Dee | Bayview Market | bored | 1161790000210404
hi: Welcome to Bayview Market. Four hours and eleven minutes left.
hi: You again. Good. Stand there and look like a line, my manager is watching.
hi: If you're here for the self-checkout, it's broken. I broke it. We don't talk about it.
am: Morning. I've been here since six. My soul gets in around ten.
night: We close at nine. I've been mentally closed since lunch.
storm: The roof leaks over canned goods, so soup is half off. It's also a bit more soup.
dark: The register is dead. I'm doing sums on my arm. Don't ask for a receipt, I'd need my arm.
bear: A bear in the park and I'm in here pricing yogurt. Story of my life.
tired: You look worse than the bananas. The bananas are marked down.
smoky: You smell like a campfire that made some decisions. Chips are in aisle two.
hot: Two cops asked me about you. I gave them my employee discount voice until they left.
armed: Is that thing loaded? Never mind. I'm not paid enough to find out.
load: You can't bring that in here. Actually, you can. It's not my floor.
sore: Oh, it's the person who knocks people down. Cleanup on aisle you.
fond: Hey, it's my favorite customer. The bar was low, but you stepped right over it.
rich: Look at you with the thick wallet. Buy the good crackers, live a little.
broke: Gum is ninety cents. I'm telling you as a friend.
again: Back already? Time moves for one of us, then.
talk: Someone returned a watermelon. Half of it. They wanted half the money.
talk: I counted the ceiling tiles. There are 212. One of them counts back.
talk: My manager calls us a family. I've met his family. They don't call either.
talk: A man buys nine lemons every Friday. Never eight. I've started living for it.
talk: They want me to say have a fresh day. I said it once. We both felt bad.
talk: The self-checkout told me I had an unexpected item. I said same.
talk: The lobster in the tank is called Greg. I'm not selling Greg. Greg listens.
talk: Someone wrote help on a dusty can of beets. I put it back. It was honest.
bye: Have a fresh day. See? Awful.
bye: Take a bag. Take two. They're the only thing here that's free.
tip: Overheard it at register two. {0}
pitch: The field bag gives you three more slots. The surplus box is one used thing nobody wanted. Relatable.
sold: Beep. That was me. The scanner's broken.
? Quick question. If a customer yells about a coupon from another store, do I cry or honk?
- Honk. > She lowers a bicycle horn under the counter. It's been there the whole time. She looks alive for a second. > mood+
- Cry. > It worked last week. He bought me a yogurt. It was our yogurt. > mood+
- Take the coupon. > Wow. A company person. In my own line. > mood-
? My manager wants an employee of the month. There's two of us, and one is the lobster.
- Vote for Greg. > Already did. He gets the parking spot. He's never even used it. > mood+ rep
- You deserve it, Dee. > Don't. I'll have to put it on my face for the photo. Here, take a coffee before I feel something. > coffee
- What does the winner get? > A pen. It's a loan. > 

@marco 2 | Marco | Keller Auto Parts | gym | 5372520360601400
hi: Bro. You came in through the push door by pulling. That's strength. Wrong, but strength.
hi: Welcome in! Every tire here is forty pounds. I know because I've dated all of them.
hi: You need parts? I need parts. My left calf is behind schedule.
am: Morning, champion. I've already had eleven eggs. Two were by accident.
eve: Evening set! That's what I call closing up. Four reps of the shutter.
storm: Rain's just the sky doing cardio, bro. Respect it, slow down in the corners.
dark: No power? I AM the power. Except for the register. That one needs power.
meet: Car meet tonight! I'll be the one lifting the back of a hatchback for no reason.
tired: Whoa. Your posture is asking for help. When did you last sleep? Sleep is legs day for the brain.
smoky: Bro, your lungs are muscles. Sort of. Don't look that up.
hot: The police did a lap past here. I flexed. They left. You're welcome.
armed: Big arms, huh? Oh. That kind. Point it at the floor, I like my floor.
load: You're carrying that with your back! Knees! KNEES! I can't watch. I'm watching.
sore: You dropped me on the pavement, bro. I did the full rep getting up, but still.
fond: My guy! My spotter! Get in here, bring it in, watch the shoulder.
again: Second set! I love commitment.
talk: I put a tractor tire in my living room. My couch is a tractor tire now. Great for the core.
talk: A customer asked for a light bulb. I said there's no such thing as a light anything.
talk: My mom still beats me at arm wrestling. She works in a bakery. Don't mess with dough people.
talk: I named the forklift Denise. She's stronger than me and we're working through it.
talk: I tried yoga. The teacher said let go of something. I'd been holding a brake disc.
talk: Protein shake is just soup that believes in itself.
talk: I once pushed a van to the gas station to save gas. Ate six burritos after. Lost money.
talk: They say money can't buy happiness, but have you seen a new set of all-terrains?
bye: Hydrate! That's not advice, that's a threat.
bye: Stay strong. Or medium. Medium's fine too.
tip: Guy between sets told me this. {0}
pitch: The rack hauls four more things. Respray cycles the color. Parts crates are by the door, lift with me, bro.
sold: BOOM. New personal best for the register.
sold.parts: Two parts, one crate. I carried it with one arm. Did you see? I can do it again.
? Be honest. One to ten. How's my left calf.
- Ten. > He hugs you. Several of your bones comment on it. He rounds down your next bill. > mood++
- It's a calf. > It is, bro. It IS a calf. Thank you. Nobody ever says it. > mood+
- The right one is better. > Silence. He turns around slowly so you can never see it again. > mood-
? Arm wrestle me for ten bucks. My mom isn't here, so I like my odds.
- You're on. > He counts to three in a language of his own. > bet10
- I'm more of a leg person. > Respect. He shows you his leg. You didn't ask. It takes a while. > mood+
- I'll wrestle your mom. > Whoa. WHOA. You'd lose, and I'd have to watch. > 

@okafor 3 | Ms. Okafor | Pinebay Savings | honest | 2389421000440413
hi: Welcome to Pinebay Savings. I'm required to smile. This is it.
hi: Good to see you. The vault is real, the plants are plastic, the pen is on a chain because of you people.
hi: Do sit down. There's no chair. The bank removed it to build trust.
am: We open at nine. I arrive at eight and enjoy the silence. You've ended it.
night: After hours I mostly guard the plastic plants.
storm: The vault is the driest room in town. No, you can't wait in it.
collector: A collector withdrew a very large sum this morning. I'm not allowed to say that. I said it slowly.
tired: You should not make financial decisions in this state. That has never stopped anyone.
smoky: I'll process this by hand so that the notes don't go through your cloud.
hot: The police asked for your statement. I offered them one of our savings brochures. They fled.
armed: I'd rather you didn't hold that in a bank. It gives people the correct idea.
load: That does not fit in a deposit box. Mr. Hanley tried with a canoe.
sore: You pushed me over in public. I've added a note to your file. It just says why.
fond: My best client. You're my only client who says hello to the plants.
rich: With this balance you could speak to our manager. He's worse than me. Keep talking to me.
broke: Your balance is what we call a learning experience.
again: Back so soon. The interest has not moved. It's one percent. It never runs.
talk: The bank wants me to say your dreams matter. Your deposits matter. Your dreams are your own business.
talk: One percent a night isn't generous. It's just more generous than your pocket.
talk: We had a robbery once. He stood in line for forty minutes and gave up. That's our security.
talk: A man asked me for a no-questions loan. I asked him why. He left. He was right.
talk: I tell everybody about the fees. Head office says I have a gift, and that I should stop.
talk: The free calendar we give out has the wrong year. We printed nine thousand.
talk: My mother says I'd be happier as a baker. My mother has never seen a balanced ledger.
talk: Do you know what we call people who read the whole contract? Nothing. It hasn't happened.
bye: Thank you for banking with us. The nearest alternative is a mattress.
bye: Goodbye. Your pen, please. The other pocket.
tip: I shouldn't share this, which is why I'm speaking quietly. {0}
pitch: One percent every midnight on anything you leave here. That's the whole trick. There is no second page.
sold: Done. I counted it twice and judged it once.
? We have a new premium account. It costs nine dollars a month and does nothing. Would you like it?
- No, thank you. > Correct. You'd be amazed how rarely I hear it. I'll remember you. > mood+
- What does it do? > It arrives in a nicer envelope. I licked it myself. > 
- Yes, please. > I won't let you. Go home and think about who raised you. > mood+ rep
? Between us, would you trust this bank?
- I trust you. > She straightens a plastic fern for longer than it needs. That was unprofessional, she says, to one of you. > mood++
- Not really. > Good. Put half here and count it every morning. That's what I do. > mood+
- Is this being recorded? > Everything is being recorded. Nobody listens. It's like being married. > 

@wendell 4 | Wendell | Harbor Motel | romantic | 0496241100480810
hi: Welcome to the Harbor Motel. Rooms by the night, metaphors by the hour.
hi: Ah, a traveler. You entered like a question the rain had asked. Is that good? I'm writing it down.
hi: One moment. She's about to confess to the lighthouse keeper. And there. How can I help?
am: Morning is when guests leave. Chapter nine is entirely about that.
night: The night shift is where love stories are written. Also where the ice machine screams.
storm: Finally, weather with some passion in it. Come in, drip on the good rug, it's for the book.
dark: Candlelight. The power company finally understands me.
tired: You have the eyes of a man in chapter twelve. We have a bed. In chapter twelve he does not take it.
smoky: You smell of regret and pine. May I use that?
hot: Officers came by asking about a guest. I described a character from my novel. They have a sketch now.
armed: A weapon on the desk in the first act. You know what that means. Please put it away before act three.
load: How far have you carried that? And does it know how you feel?
sore: You struck me down like a jealous duke. It hurt. It was also excellent material.
fond: My muse! My guest! Have you slept here enough times to be in the acknowledgments? Nearly.
again: You return. They always return. That's page one hundred and four.
talk: My heroine is called Delphine. She owns a boat and nobody has ever deserved her.
talk: I've been writing it for eleven years. It's a short book. I'm very careful.
talk: The couple in room six argue about soup. I've been transcribing. It's the best dialogue I have.
talk: A publisher wrote back. He said please stop. But he wrote please.
talk: There are only seven plots in the world. Six of them happened in room four.
talk: I put mints on the pillows and a single line of poetry under them. We've had complaints about the poetry.
talk: The ice machine and I are not speaking. It knows why.
talk: People think the harbor is romantic. It smells of diesel. So did my first love.
bye: Go, then. I'll watch from the window like someone with a window.
bye: Sleep well. If you hear typing, that's the ending changing again.
tip: A guest talked in his sleep, and I am a professional. {0}
pitch: Fifty dollars and you sleep until eight. Clean sheets. One mint. No refunds on dreams.
sold: Room two. The key sticks. Turn it as if you mean it.
? Help me with a line. The lighthouse keeper sees her boat leave. He says...
- 'You forgot your coat.' > Oh. Oh, that's devastating. He takes off his glasses. He puts them back on. You're in the book. > mood++
- 'Finally.' > He laughs so hard the bell on the desk rings by itself. It's a comedy now. Eleven years. A comedy. > mood+
- 'Nice boat.' > Get out of my lighthouse. > mood-
? Have you ever loved someone enough to carry their suitcase up four floors?
- We have a pickup. > The death of romance, he whispers, and writes that down too. > 
- Twice. > Twice! He slides you a coffee across the desk like a man passing a secret. > coffee
- What was in it? > That is chapter seventeen. How did you KNOW. > mood+

@vinnie 5 | Vinnie | Halloran Records | busker | 13339020005e0412
hi: You know who I am, right? No? That's fine. That's normal. It's been a while.
hi: Hey, hey, hey. That was the chorus, by the way. Track four. You're standing on it.
hi: Welcome to Halloran Records. Yes, I'm on the wall. Behind the fire extinguisher.
am: It's before noon. In my world this is a rumor.
night: Now we're talking. Ten at night is when a record shop wakes up. And closes, sadly.
storm: This rain's in four-four. Sloppy, but it's in four-four.
dark: Unplugged set! I trained for this. Nobody ask me to actually play.
collector: There's a collector around. If he asks, the cracked single is rare. It's not cracked, it's textured.
tired: I know that look. Forty dates, one van, a drummer who hums. Sit down, kid.
smoky: Ah, the smell of a green room. I was in a green room once. It was a corridor.
hot: The cops came in about noise. I said thank you. They meant a complaint.
armed: Easy. The last guy who brought one of those in here was my manager.
load: Load in's through the back! Sorry. Reflex. Fifteen years.
sore: You knocked me flat on Harlow Street. Biggest reaction I've had from a crowd since the tour.
fond: There's my fan club. Both of you, if you count the pants.
again: Encore! See, that's how it's done. People come back for the encore.
talk: We charted once. Number forty-one in Belgium. I've never been. I hear they still don't talk about it.
talk: Our drummer sells insurance now. He was always very worried on stage.
talk: I wrote a song about my ex. It paid for one lunch. She came to the lunch.
talk: People say vinyl sounds warmer. That's because this place has no heating.
talk: I taught a kid three chords. He's got a tour bus now. I've got the chords.
talk: The band broke up over a sandwich. It was a really good sandwich. I'd do it again.
talk: Someone asked if we have anything quiet. I pointed at my career.
talk: I sign autographs for five bucks. I'll also pay five bucks to give one. Depends on the day.
bye: You've been a great audience. Tip your cashier. I'm the cashier.
bye: Peace. Buy something loud next time.
tip: Heard it from a roadie, so subtract a third. {0}
pitch: I'll take the first guitar, amp or speaker in your bag at double what the pawn shop pays. Or buy a record and change the radio.
sold: Sold! And the crowd goes mild.
? They're reissuing our album. Limited run of twelve. Want to hear the hidden track?
- Sure. > It is four minutes of a man looking for his keys. He watches your face the whole time. You clap. He nearly cries. > mood++
- Is it on purpose? > Everything's on purpose if you print it on cardboard. > mood+
- I have to be anywhere else. > That was the title of our second album. > mood-
? Settle something. Greatest guitar solo ever: mine, or the one I ripped off?
- Yours. > He looks at the ceiling. Thank you, he tells it. Then he gives you five dollars out of the tip jar he set up for himself. > cash5
- The one you ripped off. > Yeah. Yeah, it was. God, it was good. > mood+
- Drum solo. > Security! We don't have security. SECURITY! > mood-

@hank 6 | Hank | Coastal Hardware | dog | 321a650210500110
hi: Mind the step. Colonel is asleep on it. Colonel's a dog, not a rank. He'd be a general.
hi: Morning or afternoon, whichever it is. Colonel handles the clock.
hi: Come in. If he growls, that's his happy growl. If he's quiet, put the thing back.
am: We were up at five. He wanted out. Then he wanted in. That was the meeting.
night: Late for a hardware store. Colonel thinks so too. He's looking at you.
storm: He's under the counter with the paint. Hates thunder. Loves paint. Don't tell the vet.
dark: No lights, but he knows where the screws are. By size.
bear: Colonel smelled that bear on Tuesday. I said it was the neighbor. I apologized to both.
tired: Lie down a minute. Colonel does it nineteen hours a day and look at that coat.
smoky: He's sneezing. That's a comment.
hot: Police dog came by. Colonel and him had a word. It was a long one. I think you're fine.
armed: Put that away, he's gun shy. So am I, but he's the one who'll tell people.
load: You're lifting that wrong. Colonel's embarrassed for you. Look at him.
sore: You knocked me over, and he saw it. He doesn't forget. I might. He won't.
fond: He wagged! He only does that for you and the mailman's leg.
again: He knew you'd come back. He's been staring at the door. Or at the cheese.
talk: I built him a house. Two rooms. He sleeps in mine. I sleep in his.
talk: Colonel failed obedience school. The teacher cried. He brought her a sock.
talk: He's eaten one hammer in his life. Just the one. We don't know where the handle went.
talk: Folks ask if he's a purebred. He's pure something.
talk: I left him in charge once and he sold a ladder. Full price. I don't know how.
talk: My wife said it's me or the dog. She sends him a card at Christmas.
talk: He won't walk past the bank. Good judge of character. Doesn't like fees.
talk: Vet says he's overweight. I said he's undertall.
bye: Say goodbye to Colonel. No, properly.
bye: Go easy. He worries.
tip: He dug up something, and it wasn't a bone this time. {0}
pitch: Thirty-two dollars and I'll make the first beat-up thing in your bag like new. He supervises.
sold: Good as new. He checked it. Ignore the tooth mark, that's the signature.
? He wants to know if you're a treat person or a pat person.
- Treat person. > Hank translates. Colonel closes his eyes with approval. You've been accepted into something. > mood++
- Pat person. > Colonel offers his head like a bishop offers a ring. You pat it. It's a big moment for everyone. > mood+
- I'm a cat person. > Nobody speaks. A screw rolls off a shelf somewhere. Hank covers Colonel's ears. > mood--
? You think a dog could run for mayor?
- He'd win. > That's what I said! We had buttons printed. Here, take one of the old repair kits, we needed the drawer for buttons. > part
- What's his policy? > More walks. Fewer baths. Honestly I've heard worse. > mood+ rep
- He can't talk. > Neither does the mayor, when it matters. > 

@ines 7 | Ines | Dockside Freight | gambler | 2155300053360210
hi: Bet you a dollar you're about to say you need a favor.
hi: Watch the stack on the left. I've got ten bucks on it falling before four.
hi: Dockside Freight. If it floats we ship it. If it doesn't, we have a pool going.
am: Early! That's three to one. I had you down for noon.
night: Night shift odds are better. Fewer witnesses.
storm: Every storm, somebody's crate goes for a swim. I run a small book on the color.
dark: Lights out. I had Thursday. So close.
crate: A crate went missing off a truck today. Not my truck. I'd have bet on it.
tired: I'll give you even money you fall asleep before you finish this sentence.
smoky: Three to one you forget why you came in.
hot: Patrol came by twice. I've got five bucks on a third.
armed: Whoa. The house always wins, and I'm the house. Down.
load: Bet you can't get that on a truck alone. I'm rooting for you. I'm betting against you.
sore: You put me on the floor. I had money on a slip, not a shove. Cost me four dollars.
fond: My lucky charm! Stand next to the phone, I'm waiting on a result.
again: Twice in one day. That paid nine to one. Thank you.
talk: I once bet my shoes on a crab race. I walked home. The crab waved.
talk: My husband said no more betting at the table. I bet him he couldn't stop me. He owes me a dishwasher.
talk: I don't gamble. I guess with money.
talk: Mo down the dock says the tide's never been late. I've got forever on it being late once.
talk: A pallet of clown shoes came in with no paperwork. Nobody claimed them. Not one clown.
talk: We ship things in, things out. The trick is never asking why it's warm.
talk: There's a crane operator with a glass eye. He's never dropped anything. It's the other eye I worry about.
talk: I had a system for the slots. The slots also had a system.
bye: Two bucks says you'll be back.
bye: Go on. I've got money on you leaving first.
tip: I'll give you good odds that this is true. {0}
pitch: Park within eighteen metres and I'll take three things off your truck plus a hundred and ten on top. Or buy a supply pallet for your businesses.
sold: Loaded and counted. I was off by one in my head. That's a dollar I owe me.
sold.pallet: Pallet's on the pavement outside. I've got two dollars on you dropping it.
? Coin toss. Ten dollars. I'll even use your coin.
- Heads. > She doesn't watch the coin. She watches you. That's how she does it. > bet10
- Make it five. > Careful player. I like careful players. They last longer. > bet5
- I don't gamble. > You drive that pickup with no straps on. You gamble. > mood+
? What are the odds a man forgets his own wedding anniversary three years running?
- One in ten. > Ha! He wishes. Take a coffee, I made two and I'm furious at one of them. > coffee
- Is he alright? > He's in the garage. He lives there. He knows where the blankets are. > mood+
- Ask him. > That's not how odds work. That's how arguments work. > 

@alma 8 | Alma | Harlow Tobacco | granny | 209b4610005f0813
hi: Come in, dear. Wipe your feet, and if anyone asks, I've been here all day.
hi: Hello, sweetheart. Those are the cigars, those are the cigarettes, and that door is a wall.
hi: Oh, how lovely, a visitor. Do sit where I can see both your hands. Old habit.
am: Good morning, dear. I've had my tea and burned my letters.
night: I sleep very little these days. The nights used to be the busy part.
storm: Rain washes a street very clean. We used to wait for nights like this. For the garden, I mean.
dark: No lights, and not one alarm working in the whole of town. Isn't that a wonderful feeling.
collector: That collector paid double for something I sold him in 1961. He still thinks it was his idea.
tired: You need a nap, dear. The longest I ever went was four days. Different passport, too.
smoky: Pinewood, two, and something homemade. Don't look so surprised. I have a very good nose and I used it professionally.
hot: You've got two of them behind you, dear. Tall one's slow. Go left at the bakery, they never go left.
armed: What a nice weight. Elbow in, sweetheart. Not that I'd know.
load: Lift from the corners, dear, and never use your real name on the van.
sore: You pushed an old lady. I've forgiven people for less. I've also not forgiven them for less.
fond: There's my favorite. I've put your name on something nice in the will. Not my name. A name.
rich: That's a lot of cash to carry flat, dear. Fold it in three and it sits better in a boot.
again: Back so soon? You'd have made a terrible lookout.
talk: My late husband was in imports. He imported himself, mostly.
talk: I knit now. It keeps the fingers ready. For knitting.
talk: The police captain calls me ma'am. His grandfather called me something else. He never proved it.
talk: I had a lovely little boat once. It was called several things.
talk: People ask about the scar. I tell them it was a cat. It was a very large cat, with a very large yacht.
talk: Banks were friendlier in my day. They used to leave the back door open. Well, by the time we left it was open.
talk: I do miss the girls. Two are in Portugal, one's in a home, and one's under a different name in the choir.
talk: You must try my shortbread. Everyone who tried it told me everything.
bye: Mind how you go. And vary your route home, dear.
bye: Goodbye, sweetheart. You were never here. Nor was I, if it comes to that.
tip: A little bird told me. He owes me quite a lot of money. {0}
pitch: Have a look, dear. Everything on the shelf is legal. I had it checked.
pitch.smokes: Pinewood. Steadies the hands. We gave them to the driver, always. A nervous driver ruins an evening.
pitch.cigars: Castellan. Nobody questions a person with a good cigar. I once walked out of a ministry behind one.
pitch.papers: Rolling papers. Also excellent for short messages. They dissolve in tea.
sold: Thank you, dear. No receipt, naturally.
sold.smokes: Twenty friends in a box. Do cut down eventually. I did. From sixty.
sold.cigars: There. Now walk slower, dear. Rich people are never late.
sold.papers: What are you rolling, dear? No, no. Let an old woman imagine.
poor: You're a little short, dear. I'd lend it to you, but then you'd be somebody who owes me.
? I seem to have forgotten what year I moved to Pinebay. If a nice officer asked, what would you say?
- 'She's always been here.' > Oh, you ARE good. She pats your cheek with a surprisingly hard hand. That's going to be worth something to you. > mood++ cool
- 'I don't know her.' > Even better. A natural. Take a pack for the road, and we'll never mention it. > smokes
- 'Why, what did you do?' > Do? I sell tobacco, dear. She keeps smiling. The room gets slightly colder. > mood-
? Would you hold this envelope for me until Thursday? Don't weigh it.
- Of course. > She taps it twice and puts it back in her own apron. It was a test, dear. It was full of coupons. You passed. > mood++ rep
- What's in it? > Coupons, dear. It says so on the front. In a very steady hand. > 
- It's ticking. > That's the watch inside. The coupons are for a watch. Do keep up. > mood+

@curtis 9 | Curtis | Ridgeline Arms | excop | 136417101a3a0510
hi: Please don't slam the... thank you. Welcome to Ridgeline Arms. I don't do well with noise.
hi: Hi. Hello. Sorry. You came in quite suddenly for a person using a door.
hi: Everything's unloaded. I check every ten minutes. I'll check again now.
am: Morning is best. The birds are quieter. Except the one.
night: It's late. Every sound is a sound now.
storm: Was that thunder? Say it was thunder. Say it with your whole face.
dark: Lights went out and I sat on the floor for a bit. It was a good floor. I'm fine.
bear: There's a bear in town and everybody wants shells. Nobody wants to know how the bear feels.
tired: You're swaying. Please don't fall on the display. Please don't fall near me.
smoky: Is something burning? Is it you? It's you. Okay. Okay, good.
hot: The police were here. I confessed to a library book. They hadn't asked.
armed: Oh, you brought one IN. Great. Fine. I sell them all day. Point it at a wall I don't like.
load: That looks heavy. If you drop it, could you say so first? A little countdown?
sore: You hit me. I've been hit by louder things. Not many.
fond: You always close the door gently. You don't know what that means to me.
again: You're back. I heard you from the corner. I hear everybody from the corner.
talk: I inherited the shop. I wanted a flower shop. My father said it's the same thing, people buy it when they're upset.
talk: I wear ear defenders at home. It's just me and the fridge at home. It hums.
talk: Somebody popped a balloon at my birthday. That's how we found out I can climb.
talk: Do you know which is the quietest one? The bat. I love the bat.
talk: I've never fired any of these. A man asked me how the kick is. I said emotional.
talk: My therapist told me to face my fear. I said I face it nine to nine, with a lunch break.
talk: The bell over the door used to ring. I put a sock in it. It says pfff now.
talk: I practice being calm in the mirror. He looks nervous too.
bye: Okay. Bye. Gently. That's lovely. Thank you.
bye: If you need to fire it, could you do it far away, and then not tell me?
tip: I wasn't listening. I'm always listening. {0}
pitch: Take your time. Please don't cock anything. If you do, warn me and I'll go and stand in the back.
pitch.bat: The Ash bat. It makes a sort of 'tok'. I find it soothing. Nobody ever called the police about a 'tok'.
pitch.revolver: Six shots, very accurate, very loud. Every one of them is louder than the one before. That's not science. That's me.
pitch.shotgun: That's the pump. It clears a doorway. The doorway being the one I'd be running through.
pitch.rounds: Twelve to a box. I packed them in cotton so they don't click. You can keep the cotton.
pitch.shells: Eight shells. They rattle. I'll hold them, if you don't mind, until the very last second.
sold: Sold. Good. Great. I'm going to go and hum for a bit.
sold.bat: Oh, good choice. Good, quiet choice. We should all just have bats.
sold.revolver: Six are in it already. Did you want ear plugs? I'm wearing three.
sold.shotgun: There we go. That's a big one gone. I'll sleep better, knowing it's with you. No I won't.
sold.rounds: There. Take the box from me. Take it. Thank you.
sold.shells: They rattled! Did you hear them? Okay. Bye, shells.
poor: You're a bit short, and I'm a bit relieved.
? Can I ask you something? When it goes off, do you close your eyes?
- Every time. > Oh, thank goodness. Everybody who comes in here lies about that. He quietly knocks something off the price for you. > mood++
- Never. > He nods for a long time. Then he moves the counter bell a little further from you. > mood-
- You could try the bat. > You're right. You're right. The bat. We don't talk about the bat enough. > mood+
? I'm thinking of selling candles as well. Is that a mixed message?
- It's perfect. > Lavender on the left, buckshot on the right. He writes it on his hand. You've changed a life. Here, have some of the old stock out of the window. > ammo
- Candles pop sometimes. > Do they? ...DO they? He crosses something out very hard. > mood-
- Ask Odette. > I did. She looked at my vest and left the country for a week. > 

@fern 10 | Fern | Cedar Garden Supply | stoner | 12053100312a0510
hi: Shh. Gerald's opening. Gerald's the fern. I'm also Fern. It gets confusing at parties.
hi: Hey, you. Come in slow, the seedlings had a big day.
hi: Welcome, welcome. Talk normally, they can tell when you put on a voice.
am: Mornings are for watering and secrets. I've done the watering.
night: They grow at night, you know. If you listen, it sounds like a very slow crowd.
storm: Free water from the sky and everybody runs from it. Wild.
dark: Grow lamps are off. I'm singing to them instead. It's not going great.
bear: There's a bear by the flower beds. I left him a note. It's mostly drawings.
tired: You're wilting, friend. Water, light, eight hours. It's the same for everyone.
smoky: Ohhh. I know that one. That's a good one. That's a you've-been-watering one.
hot: The uniforms asked what people buy here. I told them about compost for an hour. They have a compost bin now.
armed: We don't point things in the greenhouse. The orchids are already dramatic.
load: That's a big one. Did you repot it, or did it just come with you?
sore: You knocked me into the petunias. I'm fine. Ask the petunias, though.
fond: They lean toward the door when you come in. I'm not saying it's you. It's you.
again: You came back! I told Gerald you would. He owes me a leaf.
talk: I named the cactus Dad. He's dry, he's quiet, and you find out later that you got hurt.
talk: I tried to read the plants a thriller. The basil dropped everything.
talk: People buy seeds because they want a garden. They come back for pots because they got one.
talk: Tomatoes know when you're disappointed. That's why they split.
talk: I asked a customer what kind of soil he wanted. He said brown. He's my husband now.
talk: Someone stole a gnome last spring. He sends postcards. He's got a tan.
talk: The hose has moods. We're giving it space.
talk: If you water with cold coffee, they grow, but they get very political.
bye: Go gently. Touch some bark on the way out.
bye: Bye-bye. Gerald waved. That was the fan. But he let it.
tip: The ivy's right next to the wall and the wall's thin. {0}
pitch: Seeds, pots, bags, drippers. What you grow is between you and the light, okay? I only ask if it's happy.
pitch.seed0: Harbor Haze. Super forgiving. You could forget her for a day and she'd still text you back.
pitch.seed1: Timber Gold. Slower. She wants people to know who you are first. She's a bit like that.
pitch.seed2: Northern Fog. I don't hand these to just anyone. She remembers faces.
pitch.baggies: Zip bags. For sandwiches. That's what they say on the box, and I've never argued with a box.
pitch.pot: Terracotta. It breathes. You'll catch yourself breathing with it.
pitch.drip: Drippers. You fill the bottle, turn it over, and it does the caring for you. Twice as long between visits.
sold: Aw. Take care of each other.
sold.seed0: Tell her she's doing great. Out loud. She'll know if you just think it.
sold.seed1: Timber Gold's going out into the world! Sorry. I get like this.
sold.seed2: Northern Fog. Okay. Okay. Send me a photo when she's older.
sold.baggies: That's a lot of sandwiches, friend.
sold.pot: This one's called Marcus. You can change it, but he'll know.
sold.drip: Now they can drink without you. That's hard for a parent. Come here.
poor: You're a few leaves short. It's okay. Come back when you've bloomed.
? Be honest. Do you think plants can hear us?
- Obviously. > She takes both your hands. Hers are full of soil. Now yours are too. You get the family price from today. > mood++
- I hope not. > What did you SAY to them? > mood+
- No. > She turns the nearest pot around so that it doesn't have to look at you. > mood-
? I forgot what I was saying. Was I saying something?
- You were giving me papers. > Was I? Yeah, that sounds like me. She was not. She does. > papers
- Something about water. > Water! Yes. Do it more. That's the whole wisdom, I had it in nine words before. > mood+
- No, it was quiet. > It was, wasn't it. That was the best part of my day. > mood+

@odette 11 | Odette | Second Street Clothing | boss | 0441a210004e0413
hi: No. Sorry. That was to the jacket. Come in, we have work to do.
hi: Ah. You dressed in the dark, and you were brave enough to come out in the light.
hi: Turn around. Again. Hm. I've seen scarecrows with a point of view.
am: Nobody's beautiful before ten. I make one exception and it's me.
night: Evening light is kind to you. Stay out of the morning.
storm: A storm is only a wind machine nobody paid for. Stand in the doorway. See? Better.
dark: Without lights you look wonderful. I mean it. I can't see a thing.
tired: Those bags under your eyes are the only accessory you brought.
smoky: You smell like a sofa with a past. I can fix the clothes. The sofa is your own business.
hot: The police described you as medium. MEDIUM. I was more offended than you'll ever be.
armed: The gun is black, the shoes are brown. I'm calling the police about the shoes.
load: Is that couch part of the outfit? It's the strongest part of the outfit.
sore: You pushed me. In this coat. I've designed a jacket about it. It's ugly and it's called you.
fond: Finally, somebody who listens. I'd put you in the window, if you'd stand still.
rich: Money! Good. Now we can have an opinion.
broke: Style is free. Everything I sell is not.
again: You're back, and it's the same shirt. I'll sit down.
talk: I dressed the mayor once. He undid it in an hour. You can't tailor a personality.
talk: Everyone wants to look like themselves. I ask them why.
talk: A man asked for something that says success. I sold him sleeves.
talk: Comfortable is what you say when you've lost.
talk: Curtis from the gun shop came in for a vest. I had to leave the country for a week.
talk: There are three seasons. Autumn, winter, and people in shorts.
talk: I cut my own hair with garden scissors in the dark. That's the difference between us. Mine worked.
talk: The mannequins gossip. They say you touch everything and buy nothing.
bye: Go. Walk slower. Shoulders. I said SHOULDERS.
bye: Goodbye. If anyone asks who dressed you, say it was an accident.
tip: I hear everything through the fitting room curtain. {0}
pitch: Haircuts, hats, everything between. Go into the fitting room and come out as somebody. I'll wait.
sold: There. You've stopped apologizing with your clothes.
sold: Yes. YES. I may have to raise my prices.
sold: Hm. It's not wrong. From me that's a love letter.
poor: The look is bigger than your wallet. Take off the hat and we'll talk.
? Tell me the truth. This coat. Is it too much?
- It's not enough. > She stares at you. She puts on a second scarf. She stares at you again. You're family now, with the discount and the opinions. > mood++
- A little. > A little too much is the correct amount. You nearly had it. > 
- What coat? > She laughs once, like a stapler. Fine. That was good. I'll allow it. > mood+
? Describe your style in one word. Choose carefully, I repeat these at dinner.
- Survivor. > It shows. It shows on all sides. She fixes your collar and doesn't charge for it. > mood+
- Laundry. > Honest. Tragic, and honest. I'll tell them at dinner. > mood+ rep
- Expensive. > Say that again when it's true. > mood-

@lou 12 | Big Lou | Keller Motors | boss | 403860014b450312
hi: Heyyy, there's the buyer! I can always tell. You've got the buyer walk. Slightly lost.
hi: Welcome to Keller Motors! Biggest lot, smallest print, tallest handshake. Bend down a bit.
hi: Big Lou! That's me! Yes, I'm standing up!
am: The early bird gets the sedan! The early sedan got the bird. It's still in the grille.
night: Night deals! Same prices, but you can't see the rust. That's what I call ambience.
storm: Rain! Free car wash! I'm putting that on the invoice!
dark: Lights are out, prices are out, I am ALSO nearly out. Come here, we'll talk by lighter.
meet: Car meet tonight! I pay a third more! I've got a clean shirt on! I've got a SPEECH!
tired: My friend. You look like two hundred thousand miles. What do we need, oil? Oil?
smoky: Is that you or the engine? Don't tell me. I'll price it both ways.
hot: Officers came asking about a pickup. I tried to sell them one. They RAN.
armed: Whoa, hey! Everything's negotiable! It was ALREADY negotiable!
load: That's a trunk problem. I sell trunks! They come with a car around them!
sore: You put Big Lou on the ground. It's not far. It's the principle.
fond: My guy! My closer! I tell everybody about you! They ask me to stop!
again: Couldn't stay away! That's what a good radiator does to a person!
talk: This one had one owner. A little old lady. She drove it like she was wanted for something.
talk: I cry every time one leaves the lot. It's good for business and it's also real.
talk: They call me Big Lou because of the other Lou. He was enormous. He left. I kept the sign.
talk: There's no such thing as a bad car. There's a car that hasn't been explained yet.
talk: I took a sedan home once to meet my wife. She said it's me or the sedan. Great mileage on that sedan.
talk: You know what new car smell is? Glue. You know what my smell is? HISTORY.
talk: The horn on the coupe plays a tune. It's a different tune when you're scared.
talk: My ladder company says I'm their best customer. We don't have a high roof here.
bye: Think about it! Don't think about it too long! That's how you get a bicycle!
bye: Drive safe! Drive sold! That's my slogan! I'm working on it!
tip: I heard it across the lot, and I hear money from very far away. {0}
pitch: You buy them broken out at the yard, you fix them, you drag them here, and I pay you what they're worth. Then I cry.
pitch.parts: Repair parts! Fell off a car! ALL parts fell off a car, if you think about it!
sold: SOLD! Ring the bell! We don't have a bell! DING!
sold.parts: Two parts! Put them where the noise comes from!
sold.car: Look at her go. He takes off his hat. He's not acting. He's already got a tissue out.
sold.wreck: She's yours! Bring a rope, bring a friend, bring a tetanus certificate!
poor: You're short! It's okay! I'm ALSO short! Come back when one of us grows!
h.open: You want to TALK about it? I LOVE talking about it! Sit! There's no chair! Lean!
h.friendly: You're killing me with that smile! I've got a dentist to pay! Look at MY smile!
h.friendly: I like you! I like you so much that I'm going to tell you no, slowly!
h.firm: Whoa! Okay! He loosens his tie. It's a clip-on. It's off now.
h.firm: My father talked like that! He sold boats! He never sold one to ME!
h.bluffwin: Another dealer? With a BALLOON? How big a balloon? No. No, no, no. Take it!
h.bluffwin: Don't go to him! He whistles while he lies! I at least go quiet!
h.bluffloss: Funny, there's no other dealer in Pinebay! I checked! I was going to go and work for him!
h.bluffloss: You saw it cheaper? That was ME! That was my old sign! I should take down that sign!
h.high: For THAT much I'd want it to call me 'sir'!
h.high: He laughs so hard that a hubcap falls off the wall. It isn't even your hubcap.
h.low: That's what I paid for the air freshener!
h.low: He pretends to have a heart attack. He opens one eye to see how it's going.
h.close: Ooh! Ooh, you're in the neighborhood! I can see your porch light from here!
h.angry: That's it! The hat's going back on! When the hat's on, Big Lou is CLOSED!
h.deal: DEAL! Shake it! Shake it like you've got somewhere to put it!
h.deal: You got me! Don't tell my wife! She's also my accountant! She's also behind you!
h.out: Hat's on, friend! That's the price! Talk to the hat!
h.walk: Walk! It's what you'll be doing a lot of without a car! That wasn't nice! Come back!
? Quick! You walk past a car. It's yellow. It's got feelings. What do you say to it?
- 'How much?' > He clutches his chest. That's the most beautiful thing you can say to a car. He'll remember it when he counts your money. > mood++
- 'Hello, sunshine.' > Lou has to turn around for a moment. The yellow one's name IS Sunshine. > mood+
- Nothing. It's a car. > He puts the lid back on his pen. Very slowly. > mood-
? I need a new slogan. 'Big Lou: Cars.' Too long?
- 'Lou: Cars.' > GENIUS! We save three letters on the sign! He counts five dollars into your hand, one at a time, loudly. > cash5
- 'Big Lou: Big Deals.' > My ladder guy said the same thing! Two votes! It's a movement! > mood+
- 'Just Lou.' > ...That's what it says on my divorce papers. > mood-
";
}
