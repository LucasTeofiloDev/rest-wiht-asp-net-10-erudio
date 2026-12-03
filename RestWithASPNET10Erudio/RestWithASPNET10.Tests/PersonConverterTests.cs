using RestWithASPNET10.Data.Converter.Implementations;
using RestWithASPNET10.Data.DTO.V2;
using RestWithASPNET10.Model;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;

namespace RestWithASPNET10.Tests
{
    public class PersonConverterTests
    {
        private readonly PersonConverterV2 _converter;
        public PersonConverterTests()
        {
            _converter = new PersonConverterV2();
        }
        //PersonDTO to Person conversion test 
        [Fact]
        public void Parse_Should_Convert_PersonDTO_To_Person()
        {
            // Arrange
            var dto = new PersonDTO
            {
                Id = 1,
                FirstName = "Mahatma",
                LastName = "Gandhi",
                Address = "Porbandan - India",
                Gender = "Male",
                BirthDay = new DateTime(1869, 10, 2)
            };

            var expectedPerson = new Person
            {
                Id = 1,
                FirstName = "Mahatma",
                LastName = "Gandhi",
                Address = "Porbandan - India",
                Gender = "Male",
                BirthDate = new DateTime(1869, 10, 2)
            };
            // Act
            var person = _converter.Parse(dto);
            

            //Assert
            person.Should().NotBeNull();
            person.Id.Should().Be(expectedPerson.Id);
            person.FirstName.Should().Be(expectedPerson.FirstName);
            person.LastName.Should().Be(expectedPerson.LastName);
            person.Address.Should().Be(expectedPerson.Address);
            person.Gender.Should().Be(expectedPerson.Gender);
            person.Should()
                .BeEquivalentTo(expectedPerson);
        }
        //PersonDTO to Person conversion test 
        [Fact]
        public void Parse_Null_PersonDTO_Should_Return_Null_Person()
        {
            PersonDTO dto = null;
            var person = _converter.Parse(dto);
            person.Should().BeNull();

        }

        //Person to PersonDTO conversion test 
        [Fact]
        public void Parse_Should_Convert_Person_To_PersonDTO()
        {
            // Arrange
            var entity = new Person
            {
                Id = 1,
                FirstName = "Mahatma",
                LastName = "Gandhi",
                Address = "Porbandan - India",
                Gender = "Male",
                //BirthDay = new DateTime(1869, 10, 2)
            };

            var expectedPerson = new PersonDTO
            {
                Id = 1,
                FirstName = "Mahatma",
                LastName = "Gandhi",
                Address = "Porbandan - India",
                Gender = "Male",
                //BirthDate = new DateTime(1869, 10, 2)
            };
            // Act
            var person = _converter.Parse(entity);
            

            //Assert
            person.Should().NotBeNull();
            person.Id.Should().Be(expectedPerson.Id);
            person.FirstName.Should().Be(expectedPerson.FirstName);
            person.LastName.Should().Be(expectedPerson.LastName);
            person.Address.Should().Be(expectedPerson.Address);
            person.Gender.Should().Be(expectedPerson.Gender);
            person.Should()
                .BeEquivalentTo(expectedPerson);
        }
        //Person to PersonDTO conversion test 
        [Fact]
        public void Parse_Null_Person_Should_Return_Null_Person()
        {
            Person dto = null;
            var person = _converter.Parse(dto);
            person.Should().BeNull();

        }

        public void ParseList_Should_Convert_List_PersonDTO_To_List_Person()
        {
            // Arrange
            var dtoList = new List<PersonDTO>
            {
                new PersonDTO
                {
                    Id = 1,
                    FirstName = "Mahatma",
                    LastName = "Gandhi",
                    Address = "Porbandan - India",
                    Gender = "Male",
                    BirthDay = new DateTime(1869, 10, 2)
                },
                new PersonDTO
                {
                    Id = 2,
                    FirstName = "Martin",
                    LastName = "Luther King Jr.",
                    Address = "Atlanta - USA",
                    Gender = "Male",
                    BirthDay = new DateTime(1929, 1, 15)
                }
            };
            // Act
            var personLsit = _converter.ParseList(dtoList);
            // Assert
            personLsit.Should().NotBeNull();
            personLsit.Should().HaveCount(2);

            personLsit[0].Should().BeEquivalentTo(new Person
            {
                Id = 1,
                FirstName = "Mahatma",
                LastName = "Gandhi",
                Address = "Porbandan - India",
                Gender = "Male",
                //BirthDate = new DateTime(1869, 10, 2)
            });

            personLsit[0].FirstName.Should().Be("Mahatma");
            personLsit[1].FirstName.Should().Be("Martin");


        }
        [Fact]
        public void Parse_NullListPersonDTOShouldReturnNull()
        {
            List<PersonDTO> dtoList = null;
            var listPerson = _converter.ParseList(dtoList);
            listPerson.Should().BeNull();
        }

        [Fact]
        public void ParseList_DeveConverterListaDePersonParaListaDePersonDTO()
        {
            //arrange
            var personList = new List<Person>
            {
                new Person
                {
                    Id = 1,
                    FirstName = "Mahatma",
                    LastName = "Gandhi",
                    Address = "Porbandan - India",
                    Gender = "Male",
                },
                new Person
                {
                    Id = 2,
                    FirstName = "Martin",
                    LastName = "Luther King Jr.",
                    Address = "Atlanta - USA",
                    Gender = "Male",
                },
                new Person
                {
                    Id = 3,
                    FirstName = "Nelson",
                    LastName = "Mandela",
                    Address = "Mvezo - South Africa",
                    Gender = "Male",
                }
            };
            //act
            var personDTOList = _converter.ParseList(personList);

            //assert
            personDTOList.Should().HaveCount(3);
            personDTOList[0].Should().BeEquivalentTo(new PersonDTO
            {
                Id= 1,
                FirstName = "Mahatma",
                LastName = "Gandhi",
                Address = "Porbandan - India",
                Gender = "Male",
                BirthDay = null
            });
            
        }

        [Fact]
        public void ParseList_Vazia()
        {
            //arrange
            var personList = new List<Person>();

            //act
            var personDTOList = _converter.ParseList(personList);

            //assert
            personDTOList.Should().BeEmpty();

        }

    }
}
