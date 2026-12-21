create table visitors(
	name varchar(16) not null primary key,
	visits int not null,
	recent datetime not null,
	rating int
);

insert into visitors values('Jack', 1, now(), 5);
insert into visitors values('Jill', 1, now(), 5);

