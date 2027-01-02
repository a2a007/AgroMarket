create or alter Procedure insert_buyer(
@Businessname varchar(100),
@contactEmail varchar(100),
@City varchar(50))
as
begin
	insert into Buyer (BusinessName,ContactEmail,City)
	values (@Businessname,@contactEmail,@City);
end
go

create or alter Procedure display_buyer(
@BuyerId int =null)
as
begin
set nocount on;
select * from Buyer where @BuyerId is null or BuyerId = @BuyerId
end
go

create or alter procedure delete_buyer(
@buyerId int)
as
begin
delete from Buyer where buyerId=@buyerId
end