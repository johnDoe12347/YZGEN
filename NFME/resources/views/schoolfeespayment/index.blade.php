@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <!-- Page Header -->
                <h3 class="mb-3">
                    @if(auth()->user()->hasRole('Admin'))
                        @lang('localizationkeys.AllSchoolFeesPayments')
                    @else
                        @lang('localizationkeys.SchoolFeesPayment')
                    @endif
                </h3>

                <!-- Filter Section -->
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                <div class="mb-3 rounded">
                    <form method="GET" action="{{ route('schoolfeespayment.index') }}">
                        <div class="row g-2">
                            <div class="col-md-3">
                                <select name="class_id" class="form-select form-select" onchange="this.form.submit()">
                                    <option value="">@lang('localizationkeys.AllClasses')</option>
                                    @foreach($school_classes as $class)
                                        <option value="{{ $class->id }}" {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                            {{ $class->class_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>

                            <div class="col-md-3">
                                <select name="month" class="form-select" onchange="this.form.submit()">
                                    <option value="">@lang('localizationkeys.SelectMonth')</option>
                                    <option value="01" {{ request('month') == '01' ? 'selected' : '' }}>January</option>
                                    <option value="02" {{ request('month') == '02' ? 'selected' : '' }}>February</option>
                                    <option value="03" {{ request('month') == '03' ? 'selected' : '' }}>March</option>
                                    <option value="04" {{ request('month') == '04' ? 'selected' : '' }}>April</option>
                                    <option value="05" {{ request('month') == '05' ? 'selected' : '' }}>May</option>
                                    <option value="06" {{ request('month') == '06' ? 'selected' : '' }}>June</option>
                                    <option value="07" {{ request('month') == '07' ? 'selected' : '' }}>July</option>
                                    <option value="08" {{ request('month') == '08' ? 'selected' : '' }}>August</option>
                                    <option value="09" {{ request('month') == '09' ? 'selected' : '' }}>September</option>
                                    <option value="10" {{ request('month') == '10' ? 'selected' : '' }}>October</option>
                                    <option value="11" {{ request('month') == '11' ? 'selected' : '' }}>November</option>
                                    <option value="12" {{ request('month') == '12' ? 'selected' : '' }}>December</option>
                                </select>
                            </div>

                            <div class="col d-flex justify-content-end align-items-center">
                                    <a href="{{ route('schoolfeespayment.create') }}" class="btn btn-outline-primary btn px-4">
                                            <i class="fa-solid fa-plus"></i> @lang('localizationkeys.AddPayment')
                                    </a>
                            </div>
                        </div>
                    </form>
                </div>
                <!-- Payments Table -->
                <div class="table-responsive border rounded" >
                    <table class="table table-hover mb-0">
                        <thead class="table-light" style="position: sticky; top: 0; z-index: 1;">
                            <tr>
                                <th width="50">#</th>
                                <th>@lang('localizationkeys.Students')</th>
                                <th>@lang('localizationkeys.Class')</th>
                                <th>@lang('localizationkeys.Month')</th>
                                <th>@lang('localizationkeys.Amount')</th>
                                <th>@lang('localizationkeys.Method')</th>
                                <th>@lang('localizationkeys.Status')</th>
                                <th width="180">@lang('localizationkeys.Actions')</th>
                            </tr>
                        </thead>
                        <tbody>
                            @forelse($payments as $index => $payment)
                                <tr>
                                    <td>{{ $index + 1 }}</td>
                                    <td>
                                        <div class="small">{{ $payment->student->first_name ?? '' }}</div>
                                    </td>
                                    <td>
                                        <div class="small">{{ $payment->student->promotion->schoolClass->class_name ?? '' }}</div>
                                    </td>
                                    <td>{{ \Carbon\Carbon::parse($payment->payment_date)->format('M Y') }}</td>
                                    <td class="fw-bold">{{ number_format($payment->amount) }}</td>
                                    <td>
                                        <span class="badge bg-light text-dark">{{ $payment->payment_method }}</span>
                                    </td>
                                    <td>
                                        @php
                                            $statusClass = [
                                                'paid' => 'bg-success',
                                                'unpaid' => 'bg-danger',
                                            ][$payment->fees_status] ?? 'bg-secondary';
                                        @endphp
                                        <span class="badge {{ $statusClass }}">
                                            {{ ucfirst(str_replace(['1st', '2nd', '3rd'], ['1st ', '2nd ', '3rd '], $payment->fees_status)) }}
                                        </span>
                                    </td>
                                    <td>
                                        <div class="d-flex gap-1">
                                            <a href="{{ route('schoolfeespayment.show', $payment->id) }}"
                                                class="btn btn-sm btn-outline-primary" title="View">
                                                @lang('localizationkeys.View')
                                            </a>
                                            <a href="{{ route('schoolfeespayment.edit', $payment->id) }}"
                                                class="btn btn-sm btn-outline-primary" title="Edit">
                                                @lang('localizationkeys.Edit')
                                            </a>
                                            <form action="{{ route('schoolfeespayment.destroy', $payment->id) }}" method="POST"
                                                class="d-inline">
                                                @csrf
                                                @method('DELETE')
                                                <button type="submit" class="btn btn-sm btn-outline-danger" title="Delete"
                                                    onclick="return confirm('Are you sure?')">
                                                    @lang('localizationkeys.Delete')
                                                </button>
                                            </form>
                                        </div>
                                    </td>
                                </tr>
                            @empty
                                <tr>
                                    <td colspan="7" class="text-center text-muted py-4">
                                        <i class="bi bi-info-circle me-1"></i>
                                       @lang('localizationkeys.NoDataFound')
                                    </td>
                                </tr>
                            @endforelse
                        </tbody>
                    </table>
                    {{$payments->links()}}
                </div>
                <div class="text-end mt-2 me-2">
                    <strong>@lang('localizationkeys.TotalAmount'): </strong>
                    <span class="text-success fw-bold">{{ number_format($totalAmount) }} @lang('localizationkeys.MMK')</span>
                </div>
            </div>
        </div>
        </div>
    </div>
@endsection