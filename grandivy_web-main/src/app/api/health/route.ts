import { NextResponse } from "next/server";

async function HealthCheck() {
  return NextResponse.json({ success: true }, { status: 200 });
}

export { HealthCheck as GET };
