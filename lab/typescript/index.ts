// Lab TypeScript — điểm khởi động. Chạy: npm start  (hoặc: npx tsx index.ts)
function main(): void {
  const arr: number[] = [10, 20, 30, 40, 50];
  console.log("TypeScript lab OK:", arr, "sum =", arr.reduce((a, b) => a + b, 0));
}

main();
