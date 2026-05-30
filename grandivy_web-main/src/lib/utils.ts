/* eslint-disable @typescript-eslint/no-explicit-any */
import { clsx, type ClassValue } from "clsx";
import { twMerge } from "tailwind-merge";

export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

export function maskString(input: string): string {
  if (input.length <= 10) {
    return input;
  }

  const firstPart = input.slice(0, 5);
  const lastPart = input.slice(-5);
  // Show default '*' character to 10 characters
  const maskedPart = "*".repeat(10);

  return `${firstPart}${maskedPart}${lastPart}`;
}

export const isValidDate = (date: string): boolean => {
  const parsedDate = new Date(date);
  return !isNaN(parsedDate.getTime());
};

export function formatDateToOData(date: Date) {
  return date.toISOString().replace("Z", "") + "0000Z"; // Adding extra precision
}

export function debounce<T extends (...args: any[]) => any>(
  func: T,
  wait: number
): (...args: Parameters<T>) => void {
  let timeout: NodeJS.Timeout | null = null;

  return function (this: ThisParameterType<T>, ...args: Parameters<T>): void {
    if (timeout) {
      clearTimeout(timeout);
    }
    timeout = setTimeout(() => {
      func.apply(this, args);
    }, wait);
  };
}

export function generateRandomCharacters(length: number) {
  const characters =
    "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
  let result = "";
  for (let index = 0; index < length; index++) {
    result += characters.charAt(Math.floor(Math.random() * characters.length));
  }
  return result;
}

export function checkTimeIsWithin(startTime: string, endTime: string) {
  const currentTime = new Date().toISOString(); // Get the current time in ISO 8601 format

  // Convert to Date objects
  const start = new Date(startTime);
  const end = new Date(endTime);
  const current = new Date(currentTime);

  // Check if current time is within the range
  if (current >= start && current <= end) {
    return true;
  } else {
    return false;
  }
}

export const formatCountDown = (time: number) => {
  const minutes = Math.floor(time / 60);
  const secs = time % 60;
  return `${minutes}:${secs < 10 ? `0${secs}` : secs}`;
};
