-- Host: localhost:3306
-- Generation Time: Sep 25, 2016 at 10:48 PM
-- Server version: 5.6.33
-- PHP Version: 5.6.20

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
SET time_zone = "+00:00";

CREATE DATABASE IF NOT EXISTS QuoteDB;
USE QuoteDB;
 
CREATE TABLE IF NOT EXISTS `tblQuote` (
    `id` int NOT NULL AUTO_INCREMENT,
    `author` VARCHAR(100) NOT NULL,
    `quote` TEXT NOT NULL,
    `permalink` VARCHAR(100) NULL,
    `image` VARCHAR(100) NOT NULL,
    PRIMARY KEY (id)
);

--
-- Dumping data for table `tblGrades`
--

INSERT INTO `tblQuote`
(`id`, `author`, `quote`, `permalink`, `image`)
VALUES
(44, 'Bill Sempf', 'QA Engineer walks into a bar. Orders a beer. Orders 0 beers. Orders 999999999 beers. Orders a lizard. Orders -1 beers. Orders a sfdeljknesv.', 'http://quotes.stormconsultancy.co.uk/quotes/44', 'bill-sempf.jpg'),

(43, 'Phil Karlton', 'There are only two hard things in Computer Science: cache invalidation, naming things and off-by-one errors.', 'http://quotes.stormconsultancy.co.uk/quotes/43', 'phil-karlton.jpg'),

(42, 'Jeff Atwood', 'In software, we rarely have meaningful requirements. Even if we do, the only measure of success that matters is whether our solution solves the customer''s shifting idea of what their problem is.', 'http://quotes.stormconsultancy.co.uk/quotes/42', 'jeff-atwood.jpg'),

(41, 'Robert Sewell', 'If Java had true garbage collection, most programs would delete themselves upon execution.', 'http://quotes.stormconsultancy.co.uk/quotes/41', 'robert-sewell.jpg'),

(39, 'Bjarne Stroustrup', 'In C++ it''s harder to shoot yourself in the foot, but when you do, you blow off your whole leg.', 'http://quotes.stormconsultancy.co.uk/quotes/39', 'bjarne-stroustrup.jpg'),

(38, 'Alan Kay', 'Most software today is very much like an Egyptian pyramid with millions of bricks piled on top of each other, with no structural integrity, but just done by brute force and thousands of slaves.', 'http://quotes.stormconsultancy.co.uk/quotes/38', 'alan-kay.jpg'),

(37, 'Larry DeLuca', 'I''ve noticed lately that the paranoid fear of computers becoming intelligent and taking over the world has almost entirely disappeared from the common culture. Near as I can tell, this coincides with the release of MS-DOS.', 'http://quotes.stormconsultancy.co.uk/quotes/37', 'larry-deluca.jpg'),

(36, 'Mark Gibbs', 'No matter how slick the demo is in rehearsal, when you do it in front of a live audience, the probability of a flawless presentation is inversely proportional to the number of people watching, raised to the power of the amount of money involved.', 'http://quotes.stormconsultancy.co.uk/quotes/36', 'mark-gibbs.jpg'),

(35, 'Henry Petroski', 'The most amazing achievement of the computer software industry is its continuing cancellation of the steady and staggering gains made by the computer hardware industry.', 'http://quotes.stormconsultancy.co.uk/quotes/35', 'henry-petroski.jpg'),

(34, 'Jeremy S. Anderson', 'There are two major products that come out of Berkeley: LSD and UNIX. We don''t believe this to be a coincidence.', 'http://quotes.stormconsultancy.co.uk/quotes/34', 'jeremy-anderson.jpg'),

(32, 'Jamie Zawinski', 'Linux is only free if your time has no value.', 'http://quotes.stormconsultancy.co.uk/quotes/32', 'jamie-zawinski.jpg'),

(30, 'Richard Moore', 'The difference between theory and practice is that in theory, there is no difference between theory and practice.', 'http://quotes.stormconsultancy.co.uk/quotes/30', 'richard-moore.jpg'),

(28, 'Bjarne Stroustrup', 'There are only two kinds of programming languages: those people always bitch about and those nobody uses.', 'http://quotes.stormconsultancy.co.uk/quotes/28', 'bjarne-stroustrup.jpg'),

(27, 'Donald Knuth', 'Beware of bugs in the above code; I have only proved it correct, not tried it.', 'http://quotes.stormconsultancy.co.uk/quotes/27', 'donald-knuth.jpg'),

(26, 'Tom Van Vleck', 'We know about as much about software quality problems as they knew about the Black Plague in the 1600s. We''ve seen the victims'' agonies and helped burn the corpses. We don''t know what causes it; we don''t really know if there is only one disease. We just suffer and keep pouring our sewage into our water supply.', 'http://quotes.stormconsultancy.co.uk/quotes/26', 'tom-van-vleck.jpg'),

(25, 'N.J. Rubenking', 'Writing the first 90 percent of a computer program takes 90 percent of the time. The remaining ten percent also takes 90 percent of the time and the final touches also take 90 percent of the time.', 'http://quotes.stormconsultancy.co.uk/quotes/25', 'nj-rubenking.jpg'),

(24, 'C. A. R. Hoare', 'There are two ways of constructing a software design; one way is to make it so simple that there are obviously no deficiencies, and the other way is to make it so complicated that there are no obvious deficiencies. The first method is far more difficult.', 'http://quotes.stormconsultancy.co.uk/quotes/24', 'car-hoare.jpg'),

(23, 'James O. Coplien', 'You should name a variable using the same care with which you name a first-born child.', 'http://quotes.stormconsultancy.co.uk/quotes/23', 'james-coplien.jpg'),

(22, 'Fred Brooks', 'Einstein argued that there must be simplified explanations of nature, because God is not capricious or arbitrary. No such faith comforts the software engineer.', 'http://quotes.stormconsultancy.co.uk/quotes/22', 'fred-brooks.jpg'),

(19, 'Douglas Adams', 'I love deadlines. I like the whooshing sound they make as they fly by.', 'http://quotes.stormconsultancy.co.uk/quotes/19', 'douglas-adams.jpg'),

(18, 'Keith Bostic', 'Perl - The only language that looks the same before and after RSA encryption.', 'http://quotes.stormconsultancy.co.uk/quotes/18', 'keith-bostic.jpg'),

(17, 'Albert Einstein', 'Two things are infinite: the universe and human stupidity; and I''m not sure about the universe.', 'http://quotes.stormconsultancy.co.uk/quotes/17', 'albert-einstein.jpg'),

(16, 'Yogi Berra', 'In theory, theory and practice are the same. In practice, they''re not.', 'http://quotes.stormconsultancy.co.uk/quotes/16', 'yogi-berra.jpg'),

(15, 'E. W. Dijkstra', 'It is practically impossible to teach good programming style to students that have had prior exposure to BASIC. As potential programmers, they are mentally mutilated beyond hope of regeneration.', 'http://quotes.stormconsultancy.co.uk/quotes/15', 'ew-dijkstra.jpg'),

(14, 'E. W. Dijkstra', 'If debugging is the process of removing software bugs, then programming must be the process of putting them in.', 'http://quotes.stormconsultancy.co.uk/quotes/14', 'ew-dijkstra.jpg'),

(13, 'Mitch Ratcliffe', 'A computer lets you make more mistakes faster than any other invention in human history, with the possible exceptions of handguns and tequila.', 'http://quotes.stormconsultancy.co.uk/quotes/13', 'mitch-ratcliffe.jpg'),

(12, 'Bjarne Stroustrup', 'I have always wished for my computer to be as easy to use as my telephone; my wish has come true because I can no longer figure out how to use my telephone.', 'http://quotes.stormconsultancy.co.uk/quotes/12', 'bjarne-stroustrup.jpg'),

(11, 'Ovidiu Platon', 'I don''t care if it works on your machine! We are not shipping your machine!', 'http://quotes.stormconsultancy.co.uk/quotes/11', 'ovidiu-platon.jpg'),

(10, 'Rich Cook', 'Programming today is a race between software engineers striving to build bigger and better idiot-proof programs, and the Universe trying to produce bigger and better idiots. So far, the Universe is winning.', 'http://quotes.stormconsultancy.co.uk/quotes/10', 'rich-cook.jpg'),

(9, 'Rick Osborne', 'Always code as if the guy who ends up maintaining your code will be a violent psychopath who knows where you live.', 'http://quotes.stormconsultancy.co.uk/quotes/9', 'rick-osborne.jpg'),

(8, 'Charles Babbage', 'On two occasions I have been asked, Pray, Mr. Babbage, if you put into the machine wrong figures, will the right answers come out? I am not able rightly to apprehend the kind of confusion of ideas that could provoke such a question.', 'http://quotes.stormconsultancy.co.uk/quotes/8', 'charles-babbage.jpg'),

(7, 'Jon Ribbens', 'PHP is a minor evil perpetrated and created by incompetent amateurs, whereas Perl is a great and insidious evil, perpetrated by skilled but perverted professionals.', 'http://quotes.stormconsultancy.co.uk/quotes/7', 'jon-ribbens.jpg'),

(6, 'Bill Gates', 'Measuring programming progress by lines of code is like measuring aircraft building progress by weight.', 'http://quotes.stormconsultancy.co.uk/quotes/6', 'bill-gates.jpg'),

(5, 'Brian Kernighan', 'Debugging is twice as hard as writing the code in the first place. Therefore, if you write the code as cleverly as possible, you are, by definition, not smart enough to debug it.', 'http://quotes.stormconsultancy.co.uk/quotes/5', 'brian-kernighan.jpg'),

(4, 'Jamie Zawinski', 'Some people, when confronted with a problem, think I know, I''ll use regular expressions. Now they have two problems.', 'http://quotes.stormconsultancy.co.uk/quotes/4', 'jamie-zawinski.jpg'),

(3, 'Hofstadter''s Law', 'It always takes longer than you expect, even when you take into account Hofstadter''s Law.', 'http://quotes.stormconsultancy.co.uk/quotes/3', 'hofstadters-law.jpg'),

(2, 'Edward V Berard', 'Walking on water and developing software from a specification are easy if both are frozen.', 'http://quotes.stormconsultancy.co.uk/quotes/2', 'edward-berard.jpg'),

(1, 'C. A. R. Hoare', 'We should forget about small efficiencies, say about 97% of the time: premature optimization is the root of all evil.', 'http://quotes.stormconsultancy.co.uk/quotes/1', 'car-hoare.jpg');