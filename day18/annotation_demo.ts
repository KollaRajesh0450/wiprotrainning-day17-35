interface Person{
    name: string;
}
interface Employee extends Person{
    employeeId: number;
}

const alice : Employee = {
    name: "Rajesh",
    employeeId : 838

};
console.log(`employee : ${alice.name}, Id : ${alice.employeeId}`);