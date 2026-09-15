@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row">

        @include('layouts.left-menu')

        <div class="col mt-3">

            <p class="fw-bold fs-4">
                @lang('localizationkeys.StaffAttendanceList')
            </p>

            <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">

                <div class="bg-white card border shadow-sm p-3 mt-3">

                    <div class="card-body table-responsive">

                        <table class="table table-bordered align-middle">

                            <thead>
                                <tr>
                                    <th>#</th>
                                    <th>@lang('localizationkeys.Name')</th>
                                    <th>@lang('localizationkeys.Position')</th>
                                    <th>@lang('localizationkeys.AttendanceDate')</th>
                                    <th>@lang('localizationkeys.CheckInTime')</th>
                                    <th>@lang('localizationkeys.CheckOutTime')</th>
                                    <th>@lang('localizationkeys.InStatus')</th>
                                    <th>@lang('localizationkeys.OutStatus')</th>
                                </tr>
                            </thead>

                            <tbody>

                                @forelse($attendances as $index => $attendance)

                                    <tr>

                                        <td>
                                            {{ $attendances->firstItem() + $index }}
                                        </td>

                                        <td>
                                            {{ optional($attendance->teacher)->first_name ?? 'Unknown' }}
                                        </td>

                                        <td>
                                            {{ $attendance->position }}
                                        </td>

                                        <td>
                                            {{ \Carbon\Carbon::parse($attendance->attendanced_date)->format('Y-m-d') }}
                                        </td>

                                        <td>
                                            {{$attendance->check_in_time}}
                                        </td>

                                        <td>
                                            {{$attendance->check_out_time}}
                                        </td>

                                        <td>
                                            {{ ucfirst($attendance->status) }}
                                        </td>

                                        <td>
                                            {{ ucfirst($attendance->out_status) }}
                                        </td>

                                    </tr>

                                @empty

                                    <tr>
                                        <td colspan="7" class="text-center">
                                            No records found.
                                        </td>
                                    </tr>

                                @endforelse

                            </tbody>

                        </table>

                    </div>

                    <div class="mt-3">
                        {{ $attendances->links() }}
                    </div>

                </div>

            </div>

        </div>

    </div>
</div>
@endsection