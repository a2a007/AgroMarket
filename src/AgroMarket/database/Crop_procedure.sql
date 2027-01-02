create table Crop(
CropId int primary key identity(1,1),
CropName varchar(100) not null,
FarmId int references Farm(FarmId) );

insert into Crop values('Cocount',10);
select BusinessName,ContactEmail,City from Buyer
go

create or alter procedure insert_Crop(
@cropName varchar(100),
@farmid int)
as 
begin
	insert into crop (CropName,FarmId) values (@cropName,@farmid);
end
go

create or alter procedure display_crop(
@cropId int=null)
as
begin
	select * from crop where @cropId is null or CropId=@cropId
	group by FarmId,cropId,CropName;
end
go

create or alter procedure delete_Crop(
@cropId int)
as
begin
	delete from Crop where CropId=@cropId;
end


